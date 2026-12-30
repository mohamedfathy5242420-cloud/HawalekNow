export interface MerchantAccount {
  id: string;
  status: string;
  canPrepareAccount: boolean;
  isApproved: boolean;
  isSuspended: boolean;
}
