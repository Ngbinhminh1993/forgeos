-- Dev-only demo data. NOT a migration: never run this on a real database.
-- Same tenant ids as the Keycloak users (tenant_id claim).
-- Safe to run again: ON CONFLICT DO NOTHING.

INSERT INTO tenancy.tenants ("Id", "Name", "Status") VALUES
  ('0193f5a0-0000-7000-8000-00000000000a', 'Kranji Machine Care', 'Active'),
  ('0193f5a0-0000-7000-8000-00000000000b', 'Sunrise Bottling',    'Active')
ON CONFLICT DO NOTHING;

INSERT INTO tenancy.organizations ("Id", "TenantId", "Name") VALUES
  ('0193f5a0-0000-7000-8000-0000000000a1', '0193f5a0-0000-7000-8000-00000000000a', 'Kranji Workshop'),
  ('0193f5a0-0000-7000-8000-0000000000b1', '0193f5a0-0000-7000-8000-00000000000b', 'Sunrise Plant 1')
ON CONFLICT DO NOTHING;

INSERT INTO tenancy.users ("Id", "TenantId", "Email", "DisplayName", "Role") VALUES
  ('0193f5a0-0000-7000-8000-0000000000a9', '0193f5a0-0000-7000-8000-00000000000a', 'eric.test@kranji.com.sg', 'Eric Test', 'TenantAdmin'),
  ('0193f5a0-0000-7000-8000-0000000000b9', '0193f5a0-0000-7000-8000-00000000000b', 'tech.test@kranji.com.sg', 'Tech Test', 'Technician')
ON CONFLICT DO NOTHING;