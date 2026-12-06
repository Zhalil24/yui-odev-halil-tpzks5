import type { ReactNode } from 'react';
import { Link, Outlet, useLocation } from 'react-router';
import {
  AppBar,
  Box,
  Button,
  Chip,
  Drawer,
  List,
  ListItemButton,
  ListItemIcon,
  ListItemText,
  Toolbar,
  Typography,
} from '@mui/material';
import DashboardOutlinedIcon from '@mui/icons-material/DashboardOutlined';
import PeopleOutlineIcon from '@mui/icons-material/PeopleOutline';
import AssessmentOutlinedIcon from '@mui/icons-material/AssessmentOutlined';
import LogoutIcon from '@mui/icons-material/Logout';
import { useAppDispatch, useAppSelector } from '../store/hooks';
import { logout, selectIsAdmin } from '../store/slices/authSlice';

const DRAWER_WIDTH = 232;

interface NavItem {
  label: string;
  path: string;
  icon: ReactNode;
  adminOnly?: boolean;
}

const navItems: NavItem[] = [
  { label: 'Panel', path: '/', icon: <DashboardOutlinedIcon /> },
  { label: 'Müşteriler', path: '/customers', icon: <PeopleOutlineIcon />, adminOnly: true },
  { label: 'Raporlar', path: '/reports', icon: <AssessmentOutlinedIcon />, adminOnly: true },
];

export function MainLayout() {
  const dispatch = useAppDispatch();
  const location = useLocation();
  const email = useAppSelector((state) => state.auth.email);
  const role = useAppSelector((state) => state.auth.role);
  const isAdmin = useAppSelector(selectIsAdmin);

  const isSelected = (path: string) =>
    path === '/' ? location.pathname === '/' : location.pathname.startsWith(path);

  return (
    <Box sx={{ display: 'flex', minHeight: '100vh' }}>
      <AppBar position="fixed" sx={{ zIndex: (theme) => theme.zIndex.drawer + 1 }}>
        <Toolbar>
          <Typography variant="h6" sx={{ flexGrow: 1 }}>
            YUI Finans
          </Typography>
          <Typography variant="body2" sx={{ mr: 1, display: { xs: 'none', sm: 'block' } }}>
            {email}
          </Typography>
          <Chip label={role === 'Admin' ? 'Yönetici' : 'Müşteri'} size="small" color="secondary" sx={{ mr: 2 }} />
          <Button color="inherit" startIcon={<LogoutIcon />} onClick={() => dispatch(logout())}>
            Çıkış
          </Button>
        </Toolbar>
      </AppBar>

      <Drawer
        variant="permanent"
        sx={{
          width: DRAWER_WIDTH,
          flexShrink: 0,
          '& .MuiDrawer-paper': { width: DRAWER_WIDTH, boxSizing: 'border-box' },
        }}
      >
        <Toolbar />
        <List sx={{ px: 1 }}>
          {navItems
            .filter((item) => !item.adminOnly || isAdmin)
            .map((item) => (
              <ListItemButton
                key={item.path}
                component={Link}
                to={item.path}
                selected={isSelected(item.path)}
                sx={{ borderRadius: 2, mb: 0.5 }}
              >
                <ListItemIcon>{item.icon}</ListItemIcon>
                <ListItemText primary={item.label} />
              </ListItemButton>
            ))}
        </List>
      </Drawer>

      <Box component="main" sx={{ flexGrow: 1, p: 3 }}>
        <Toolbar />
        <Outlet />
      </Box>
    </Box>
  );
}
