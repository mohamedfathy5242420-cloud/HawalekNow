export function destination(language: string, admin: boolean, target: string | null) {
  const account = '/' + language + (admin ? '/admin/account' : '/account');
  return target === account + '/sessions' ? target : account;
}
