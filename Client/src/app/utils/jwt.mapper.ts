import {User} from '../store/models/User';
import {JwtPayload, ROLE_CLAIM} from '../store/models/JwtPayload';

export function mapJwtToUser(
  payload: JwtPayload,
  token: string
): User {
  const rolesRaw = 
    payload.role??
    payload[ROLE_CLAIM];
    const roles: string[] = 
      ! rolesRaw
      ? []
      : Array.isArray(rolesRaw)
      ?rolesRaw
      :[rolesRaw];
  return {
    id: payload.nameid?? payload.sub?? '',
    email: payload.email,
    firstName: payload.firstName,
    lastName: payload.lastName,
    role: roles,
    token
  };
}
