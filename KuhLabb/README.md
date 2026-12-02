# KuhLabb — магазин WPF

Проект использует WPF и SQL Server. Строка подключения находится в `Data/StoreDatabase.cs`:

```text
Server=.\SQLEXPRESS;Database=AuthAppDB;Trusted_Connection=True;TrustServerCertificate=True
```

Измените имя сервера и базы при необходимости. База должна содержать `dbo.Users` со столбцами `Id`, `FullName`, `Login`, `Password`, `RoleId`. Идентификаторы ролей: 1 — администратор, 2 — пользователь, 3 — менеджер.

При старте приложение создаёт таблицы `KuhProducts`, `KuhCustomers` и `KuhCart`, не изменяя существующие таблицы пользователей и ролей. Затем откройте `KuhLabb.slnx` в Visual Studio и запустите проект.

Примечание: пароли сравниваются с существующей схемой `Users.Password`; для реального приложения следует хранить только стойкие хеши паролей.
