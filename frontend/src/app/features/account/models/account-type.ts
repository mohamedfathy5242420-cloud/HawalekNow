export const accountTypes = ['Customer', 'Merchant', 'Admin'] as const;
export type AccountType = (typeof accountTypes)[number];
export type PublicType = Exclude<AccountType, 'Admin'>;
