import { createAsyncThunk } from '@reduxjs/toolkit';
import { toApiError, type ApiError } from '../api/apiError';

/**
 * createAsyncThunk with a typed ApiError as the rejected value, so every slice handles errors the same way
 * and components can `await dispatch(thunk(arg)).unwrap()` and catch an ApiError.
 */
export function createApiThunk<Returned, Arg = void>(typePrefix: string, request: (arg: Arg) => Promise<Returned>) {
  return createAsyncThunk<Returned, Arg, { rejectValue: ApiError }>(typePrefix, async (arg, { rejectWithValue }) => {
    try {
      return await request(arg);
    } catch (error) {
      return rejectWithValue(toApiError(error));
    }
  });
}
