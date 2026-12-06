import { configureStore } from '@reduxjs/toolkit';
import accountsReducer from './slices/accountsSlice';
import authReducer from './slices/authSlice';
import customersReducer from './slices/customersSlice';
import notificationReducer from './slices/notificationSlice';
import { sessionListener } from './sessionListener';

export const store = configureStore({
  reducer: {
    auth: authReducer,
    customers: customersReducer,
    accounts: accountsReducer,
    notification: notificationReducer,
  },
  middleware: (getDefaultMiddleware) => getDefaultMiddleware().prepend(sessionListener.middleware),
});

export type RootState = ReturnType<typeof store.getState>;
export type AppDispatch = typeof store.dispatch;
