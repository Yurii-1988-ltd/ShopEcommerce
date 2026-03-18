export const ROLE_CLAIM =
  'http://schemas.microsoft.com/ws/2008/06/identity/claims/role';

export interface JwtPayload {
  sub?: string;
  nameid: string;          // ClaimTypes.NameIdentifier
  email: string;
  firstName: string;
  lastName: string;
  role?: string | string[];
  exp: number;
  iss: string;
  aud: string;
  [ROLE_CLAIM]?: string| string[];
}

