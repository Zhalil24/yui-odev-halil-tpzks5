import { configureStore } from '@reduxjs/toolkit';
import accountsReducer from './slices/accountsSlice';
import authReducer from './slices/authSlice';
import customersReducer from './slices/customersSlice';
import notificationReducer from './slices/notificationSlice';
import reportsReducer from './slices/reportsSlice';
import transactionsReducer from './slices/transactionsSlice';
import { sessionListener } from './sessionListener';

export const store = configureStore({
  reducer: {
    auth: authReducer,
    customers: customersReducer,
    accounts: accountsReducer,
    transactions: transactionsReducer,
    reports: reportsReducer,
    notification: notificationReducer,
  },
  middleware: (getDefaultMiddleware) => getDefaultMiddleware().prepend(sessionListener.middleware),
});

export type RootState = ReturnType<typeof store.getState>;
export type AppDispatch = typeof store.dispatch;
