# Pruebas manuales

Usar dos cuentas de usuario y una de administrador.

## Autenticación
- [ ] Registrar una cuenta (correo válido, contraseña ≥ 8 caracteres con un número).
- [ ] Verificar que tras registrarse entra directo al dashboard.
- [ ] Cerrar sesión y volver a entrar.
- [ ] Entrar con contraseña incorrecta → mensaje de error.
- [ ] Abrir `/Transactions` sin sesión → redirige al login.

## Movimientos
- [ ] Crear un ingreso y un gasto.
- [ ] Al cambiar el tipo, el selector solo muestra categorías de ese tipo.
- [ ] Valor 0 o negativo → no se guarda (RN-03).
- [ ] Editar y eliminar un movimiento propio.
- [ ] Filtrar por fechas, tipo y categoría; revisar los totales.
- [ ] Con otra cuenta, abrir `/Transactions/Edit/{id}` de la primera → página "No encontramos lo que buscas" (404, RF-20).
- [ ] Abrir una dirección inexistente (ej. `/no/existe`) → página 404 con botón "Volver al inicio".

## Categorías
- [ ] Crear una categoría personal.
- [ ] Desactivarla → ya no aparece al registrar movimientos.
- [ ] Intentar eliminar una categoría con movimientos → mensaje de error (RN-09).
- [ ] La categoría personal no aparece en la otra cuenta.

## Presupuestos
- [ ] Crear un presupuesto de "Alimentación" para el mes actual.
- [ ] Registrar gastos hasta superar el 80 % → aviso amarillo.
- [ ] Superar el límite → alerta roja en Presupuestos y en el dashboard (RN-08).
- [ ] Fecha final anterior a la inicial → error de validación.

## Reportes y dashboard
- [ ] El dashboard muestra saldo = ingresos − gastos.
- [ ] Gráfico de dona con los gastos del mes.
- [ ] Reportes: cambiar el rango y ver gráfico de barras y tabla por categoría.

## Administrador
- [ ] Usuario normal abre `/Users` → acceso denegado (RN-12).
- [ ] Admin ve la lista de usuarios, crea uno y lo edita.
- [ ] Admin desactiva un usuario → ese usuario no puede iniciar sesión (RN-10).
- [ ] Admin no puede desactivarse a sí mismo.

## API
- [ ] `GET /openapi/v1.json` responde.
- [ ] Con sesión iniciada, `GET /api/transactions` devuelve tus movimientos.
- [ ] `POST /api/transactions` con categoría inválida → 400.
- [ ] Sin sesión, `GET /api/transactions` → 401 (no redirige al login).
- [ ] Movimientos → "Registro rápido": al cambiar el tipo se recargan las categorías.
- [ ] Registro rápido con valor 0 (quitando `min` en las herramientas del navegador) → el servidor responde 400 y se muestra "El valor debe ser mayor a cero."
- [ ] Registro rápido válido → la lista se recarga con el nuevo movimiento.
- [ ] Eliminar desde la lista → la fila desaparece y los totales se recalculan sin recargar.
- [ ] Detener el servidor e intentar eliminar → mensaje "No hay conexión con el servidor".
