import { useEffect, useState } from 'react';
import { useNavigate } from 'react-router';
import { Box, Button, InputAdornment, TextField } from '@mui/material';
import AddIcon from '@mui/icons-material/Add';
import SearchIcon from '@mui/icons-material/Search';
import { PageHeader } from '../../components/common/PageHeader';
import { LoadingState } from '../../components/common/LoadingState';
import { ErrorAlert } from '../../components/common/ErrorAlert';
import { CustomerTable } from '../../components/customers/CustomerTable';
import { CustomerFormDialog } from '../../components/customers/CustomerFormDialog';
import { useAppDispatch, useAppSelector } from '../../store/hooks';
import { fetchCustomers, setCustomerQuery } from '../../store/slices/customersSlice';

const SEARCH_DEBOUNCE_MS = 400;

export function CustomersPage() {
  const dispatch = useAppDispatch();
  const navigate = useNavigate();
  const { query, list, listStatus, listError } = useAppSelector((state) => state.customers);
  const [searchInput, setSearchInput] = useState(query.search ?? '');
  const [dialogOpen, setDialogOpen] = useState(false);

  // Any change of the query (page, size, search) reloads the list.
  useEffect(() => {
    dispatch(fetchCustomers(query));
  }, [dispatch, query]);

  // Wait until the user stops typing before searching.
  useEffect(() => {
    if (searchInput === (query.search ?? '')) {
      return;
    }
    const timer = setTimeout(() => dispatch(setCustomerQuery({ search: searchInput, page: 1 })), SEARCH_DEBOUNCE_MS);
    return () => clearTimeout(timer);
  }, [dispatch, searchInput, query.search]);

  return (
    <>
      <PageHeader
        title="Müşteriler"
        subtitle="Müşterileri arayın, yeni müşteri oluşturun"
        actions={
          <Button variant="contained" startIcon={<AddIcon />} onClick={() => setDialogOpen(true)}>
            Yeni müşteri
          </Button>
        }
      />

      <Box sx={{ mb: 2 }}>
        <TextField
          placeholder="Ad, soyad veya e-posta ara"
          size="small"
          value={searchInput}
          onChange={(event) => setSearchInput(event.target.value)}
          sx={{ width: { xs: '100%', sm: 360 } }}
          slotProps={{
            input: {
              startAdornment: (
                <InputAdornment position="start">
                  <SearchIcon fontSize="small" />
                </InputAdornment>
              ),
            },
          }}
        />
      </Box>

      {listError && <ErrorAlert message={listError} onRetry={() => dispatch(fetchCustomers(query))} />}
      {listStatus === 'loading' && !list && <LoadingState />}
      {list && (
        <CustomerTable
          customers={list.items}
          totalCount={list.totalCount}
          page={query.page}
          pageSize={query.pageSize}
          onPageChange={(page) => dispatch(setCustomerQuery({ page }))}
          onPageSizeChange={(pageSize) => dispatch(setCustomerQuery({ pageSize, page: 1 }))}
          onSelect={(customer) => navigate(`/customers/${customer.id}`)}
        />
      )}

      <CustomerFormDialog
        open={dialogOpen}
        onClose={() => setDialogOpen(false)}
        onCreated={(customer) => {
          setDialogOpen(false);
          navigate(`/customers/${customer.id}`);
        }}
      />
    </>
  );
}
