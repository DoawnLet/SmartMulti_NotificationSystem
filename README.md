# SmartMulti Notification System

## 1. Gioi thieu

SmartMulti Notification System la he thong thong bao da kenh duoc xay dung theo huong event-driven, su dung Outbox Pattern + RabbitMQ + Worker de dam bao do tin cay khi gui thong bao den nguoi dung.

Muc tieu cua service:

- Tao thong bao tu API.
- Luu thong bao va Outbox cung transaction.
- Day message qua queue de xu ly bat dong bo.
- Gui thong bao qua kenh Push/InApp (co the mo rong Email/SMS).
- Ho tro retry, dead-letter queue, idempotency va observability.

## 2. Kien truc tong quan

He thong gom cac project:

- SmartMulti_NotificationSystem: Web API.
- Notification.Application: service layer, use-case, DTO.
- Notification.Domain: entity, enum, interface.
- Notification.Infrastructure: EF Core, repository, publisher, template/security/audit.
- Notification.Worker: RabbitMQ listener, outbox dispatcher, channel sender.
- Notification.Tests: test template/security/reliability.

Luong chay:

1. API nhan request tao thong bao.
2. Luu `Notifications` + `OutboxMessages` trong cung transaction.
3. Worker `OutboxDispatcher` doc outbox va publish qua RabbitMQ.
4. `RabbitMqListener` consume message, xu ly qua orchestrator channel.
5. Channel sender gui thong bao den nguoi dung.
6. Idempotency dam bao cung message khong bi xu ly lap.

## 3. Tinh nang chinh

- Outbox Pattern (tranh mat message).
- RabbitMQ retry queue + dead-letter queue.
- Consumer idempotency voi `ProcessMessages`.
- Channel strategy (Push/InApp; co the mo rong provider).
- Template + localization cho noi dung thong bao.
- Content security sanitize.
- Audit log cho cac hanh dong quan trong.
- Metrics co ban va health check endpoint.
- Circuit breaker cho provider de degrade an toan khi loi hang loat.

## 4. Yeu cau moi truong

- .NET SDK 10
- SQL Server
- Docker (de chay RabbitMQ nhanh)

## 5. Chay RabbitMQ

```bash
docker run -d --name rabbitmq \
  -p 5672:5672 -p 15672:15672 \
  rabbitmq:3-management
```

RabbitMQ UI:

- URL: http://localhost:15672
- Username: guest
- Password: guest

## 6. Cau hinh secrets

Dat secrets cho API va Worker:

```bash
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "YOUR_SQL_CONNECTION" --project SmartMulti_NotificationSystem/SmartMulti_NotificationSystem.csproj

dotnet user-secrets set "ConnectionStrings:DefaultConnection" "YOUR_SQL_CONNECTION" --project Notification.Worker/Notification.Worker.csproj

dotnet user-secrets set "RabbitMQ:Host" "localhost" --project Notification.Worker/Notification.Worker.csproj
dotnet user-secrets set "RabbitMQ:Username" "guest" --project Notification.Worker/Notification.Worker.csproj
dotnet user-secrets set "RabbitMQ:Password" "guest" --project Notification.Worker/Notification.Worker.csproj

dotnet user-secrets set "Providers:FCM:ServerKey" "YOUR_FCM_SERVER_KEY" --project Notification.Worker/Notification.Worker.csproj
```

## 7. Chay project

Chay API:

```bash
ASPNETCORE_ENVIRONMENT=Development dotnet run --project SmartMulti_NotificationSystem/SmartMulti_NotificationSystem.csproj
```

Chay Worker:

```bash
DOTNET_ENVIRONMENT=Development dotnet run --project Notification.Worker/Notification.Worker.csproj
```

Kiem tra health:

```bash
curl http://localhost:5211/health
```

## 8. API co ban

- POST `/api/notification`: tao thong bao.
- GET `/api/notification/user/{userId}`: lay danh sach thong bao cua user.
- PATCH `/api/notification/{userNotificationId}/read`: danh dau da doc.

## 9. Luu y van hanh

- Dam bao SQL Server account co quyen vao DB `NotificationSystem`.
- Neu thay `PRECONDITION_FAILED` queue arg mismatch, xoa queue cu roi chay lai worker.
- Khong commit credentials vao source code, chi dat trong User Secrets / CI Secret Store.

## 10. Huong mo rong tiep

- Device token management cho push theo mobile app.
- Provider webhook xu ly trang thai gui that bai/thanh cong.
- Dashboard metrics + canh bao (retry spike, DLQ spike, provider open circuit).
- Rate limiting theo user/topic de tranh spam.
