# Gector Sale — кабинет покупателя / Buyer Cabinet

[Русский](#русский) · [English](#english)

> **Демо (HTTPS):** `https://<ваш-домен>` — укажите адрес после публикации на VPS (см. [«Развёртывание на VPS»](#развёртывание-на-vps-docker--nginx--https)).
> **Репозиторий:** https://github.com/programistro/gector-sale
>
> **Demo (HTTPS):** `https://<your-domain>` — fill in the address after deploying to your VPS (see [“Deploying to a VPS”](#deploying-to-a-vps-docker--nginx--https)).

---

## Русский

### О проекте

Полнофункциональный учебный кабинет покупателя для вымышленной торговой компании **Gector Sale**: SPA на Vue 3 + TypeScript, REST API на ASP.NET Core (.NET 11) и база PostgreSQL. Покупатель открывает заявку № 853933 и видит, на каком этапе обработка, что уже подобрано у поставщиков, сколько это стоит, какая позиция ещё ждёт подбора, что нужно сделать дальше и какой счёт можно скачать.

Демо открывается по прямой HTTPS-ссылке **без входа и регистрации**: шесть демо-заявок создаются в базе при первом запуске. Подтверждение предложения и учебная оплата меняют состояние на сервере и сохраняются после перезагрузки страницы; кнопка «Сбросить демо» на витрине возвращает все шесть сценариев к исходным состояниям.

Что реализовано:

- **бэкенд ASP.NET Core + PostgreSQL:** контроллеры, Swagger/OpenAPI, EF Core-миграции и сиды, применяемые при старте;
- **публичный API покупателя:** получение заявки, подтверждение предложения, учебная оплата с `Idempotency-Key`, скачивание PDF-счёта, сгенерированного на лету;
- **витрина `/`** с шестью сценариями из API, состояниями загрузки/ошибки и кнопкой сброса демо;
- **страница заявки `/order?state=...`** с этапами обработки, отдельным статусом оплаты, блоком действия покупателя и обработкой ошибок/конфликтов;
- **серверная машина состояний:** `received → matching → offer → confirmed → shipment → shipped`, проверка допустимости переходов и ответы `409` при конфликте;
- **идемпотентность и аудит:** повторные подтверждение/оплата безопасны, конфликт ключа идемпотентности даёт `409`, каждое изменение пишется в `audit_entries`;
- **счёт PDF на лету** из неизменяемого снимка счёта (`invoices.snapshot_json`), кириллица через встроенный Noto Sans; файлы не хранятся на диске и не лежат в публичном каталоге;
- **служебный API персонала** под заголовком `X-Staff-Token`: подбор позиции, публикация предложения и счёта, передача в отгрузку, отметка отгрузки (без admin-интерфейса);
- **10 товарных позиций** и те же учебные суммы: 9 из 10 — **131 786 ₽**, все 10 — **136 366 ₽** (с демо-позицией № 10);
- переключение языка интерфейса **RU / EN**, адаптивная вёрстка, доступность с клавиатуры;
- **Docker Compose:** `postgres` + `api` + `gector-sale` (nginx со статикой и проксированием `/api/`, `/swagger`, `/health`).

### Стек и почему он выбран

| Технология | Зачем |
| --- | --- |
| **Vue 3 + TypeScript + Vite** | Компактное SPA; TypeScript строго описывает контракт API и предметную область, Vite даёт быстрый dev-сервер и сборку. |
| **vue-router (history mode)** | Прямые ссылки `/order?state=...`; nginx отдаёт `index.html` для SPA-маршрутов. |
| **vue-i18n** | Полноценные RU/EN тексты интерфейса, включая состояния загрузки и ошибок; язык сохраняется в `localStorage`. |
| **Свой CSS на custom properties** | Авторский дизайн без тяжёлой UI-библиотеки; токены в `src/styles/tokens.css`, полный контроль над мобильной вёрсткой и длинными названиями. |
| **Manrope (self-hosted)** | Подключён через `@fontsource-variable/manrope`, без внешних CDN и проблем с CSP. |
| **ASP.NET Core (.NET 11) + контроллеры** | Явный REST-контракт, ProblemDetails для ошибок, встроенный DI, Swagger/OpenAPI и простой старт в контейнере. |
| **PostgreSQL 16 + EF Core 11 (Npgsql)** | Транзакционная реляционная база для заказов, счетов, платежей, аудита и идемпотентности; миграции и сиды применяются при старте API. |
| **PDFsharp 6.5.1 + Noto Sans** | Генерация валидного PDF-счёта на лету из снимка счёта, с кириллицей и шрифтами внутри файла. Лицензия PDFsharp — **AGPL-3.0-only** (см. раздел о лицензиях). |
| **Vitest** | Юнит-тесты предметной логики фронтенда: суммы, сценарии, маппинг API, ошибки, форматирование. |
| **Docker Compose + nginx** | Воспроизводимый стек из трёх сервисов: PostgreSQL, API и nginx со статикой и reverse proxy. |

Отдельного проекта автотестов для бэкенда нет (по согласованному объёму задания); API проверялся вручную через curl/Swagger и сквозными сценариями, фронтенд покрыт 15 юнит-тестами.

### Архитектура и доступ

```text
браузер → nginx (gector-sale:80) ──статикой──▶ /, /order
                              ├──/api/──────▶ api:8080 ──▶ postgres:5432
                              ├──/swagger───▶ api:8080
                              └──/health────▶ api:8080
```

- **Демо-заказы** (`is_demo = true`) имеют ключи `received`, `matching`, `offer`, `confirmed`, `shipment`, `shipped` и токены `demo-token-<key>`. При `Demo:PublicAccess=true` (по умолчанию) они доступны без токена — этого требует демо по прямой ссылке.
- **Не-демо заказы** и демо-заказы при `Demo:PublicAccess=false` требуют токен доступа заказа: заголовок `X-Order-Token` или query-параметр `?token=`. Сравнение токенов выполняется за постоянное время.
- Фронтенд берёт `token` из query-строки (`/order?state=<publicId>&token=<accessToken>`), передаёт его в заголовке `X-Order-Token` и автоматически добавляет в ссылку на PDF.
- **API персонала** `/api/staff/*` защищён общим токеном `X-Staff-Token` (`Staff:Token`, по умолчанию `gector-demo-staff-token`). Это демо-уровень: ролей, пользователей и admin-интерфейса нет.
- `POST /api/demo/reset` публичен при `Demo:PublicAccess=true`; при закрытом демо требует `X-Staff-Token`.
- Все ответы `/api` отдаются с `Cache-Control: no-store`; PDF — с `no-store` и `Content-Disposition: attachment`. Swagger доступен на `/swagger` (в nginx для него отдельно ослаблен CSP, у SPA CSP строгий).

### Локальный запуск

#### Вариант 1: весь стек в Docker Compose (рекомендуется)

Требуются Docker Engine и плагин Docker Compose.

```bash
docker compose up -d --build
# приложение: http://127.0.0.1:8080
# Swagger:    http://127.0.0.1:8080/swagger
# здоровье:   http://127.0.0.1:8080/health
docker compose logs -f api gector-sale
docker compose down
```

По умолчанию наружу публикуется только `127.0.0.1:8080` — перед приложением ставится reverse proxy с HTTPS. Для прямого доступа из сети (например, проверки с другого устройства) задайте `APP_BIND=0.0.0.0 APP_PORT=8080 docker compose up -d --build`.

Переменные окружения Compose:

| Переменная | По умолчанию | Назначение |
| --- | --- | --- |
| `POSTGRES_PASSWORD` | `gector_demo_password` | Пароль пользователя `gector` в PostgreSQL; используется и API. |
| `STAFF_TOKEN` | `gector-demo-staff-token` | Токен для `/api/staff/*` и закрытого сброса демо (`Staff:Token`). |
| `DEMO_PUBLIC_ACCESS` | `true` | Публичный доступ к демо-заказам без токена (`Demo:PublicAccess`). |
| `APP_BIND` | `127.0.0.1` | Адрес публикации nginx на хосте. |
| `APP_PORT` | `8080` | Порт nginx на хосте. |

Для переопределения в продакшене создайте `.env` рядом с `docker-compose.yml` (например, `POSTGRES_PASSWORD=...`, `STAFF_TOKEN=...`, `DEMO_PUBLIC_ACCESS=true`). Файл `.env` не коммитится.

#### Вариант 2: разработка локально

Требуются Node.js 20+ (Docker использует Node 22 LTS; проверено на Node 22/26), .NET SDK 11 и PostgreSQL 16 (можно поднять контейнером).

Фронтенд:

```bash
npm ci
npm run dev            # http://127.0.0.1:5173, /api проксируется на 127.0.0.1:8081
npm test               # Vitest, 15 тестов
npm run build          # проверка типов + production-сборка в dist/
npm run preview        # предпросмотр сборки: http://127.0.0.1:4173
```

Цель прокси для dev-сервера можно переопределить через `VITE_API_PROXY_TARGET` (по умолчанию `http://127.0.0.1:8081`). Без запущенного API страницы покажут состояние ошибки с кнопкой «Повторить».

Бэкенд:

```bash
# PostgreSQL для разработки (порт 5433, чтобы не конфликтовать с системным 5432)
docker run --name gector-pg-dev -d --rm \
  -e POSTGRES_DB=gector_sale -e POSTGRES_USER=gector \
  -e POSTGRES_PASSWORD=gector_demo_password \
  -p 127.0.0.1:5433:5432 postgres:16

# API: миграции и сид шести демо-заказов применяются при старте
ConnectionStrings__Default='Host=127.0.0.1;Port=5433;Database=gector_sale;Username=gector;Password=gector_demo_password' \
ASPNETCORE_URLS='http://127.0.0.1:8081' \
dotnet run --project backend
```

API будет доступен на `http://127.0.0.1:8081`, Swagger — на `http://127.0.0.1:8081/swagger`. Для работы с миграциями EF Core: `dotnet tool restore`, затем `dotnet ef migrations add <Name> --project backend` (локальный манифест `dotnet-tools.json`).

### Структура проекта

```text
.
├── brief.md, order.json, positions.csv, invoice-demo.pdf  # исходные материалы, не изменялись
├── backend/
│   ├── Program.cs, appsettings.json, GectorSale.Api.csproj, Dockerfile
│   ├── Controllers/                      # OrdersController, DemoController, StaffController
│   ├── Contracts/                        # DTO заказа и запросы персонала
│   ├── Domain/                           # состояния, исключения, настройки, снимок счёта
│   ├── Services/                         # workflow, доступ, идемпотентность, PDF, staff-auth
│   ├── Data/                             # AppDbContext, сущности, DemoSeeder, Migrations/
│   ├── Seed/order.json                   # точная копия исходного order.json (для сида)
│   └── Assets/Fonts/                     # Noto Sans + OFL.txt + NOTICE.md
├── src/
│   ├── api/client.ts                     # fetch-клиент API, ошибки, Idempotency-Key
│   ├── state/orderMeta.ts                # номер текущей заявки для заголовка/витрины
│   ├── components/                       # шапка, степпер, позиции, итог, реквизиты, действие
│   ├── domain/                           # типы, маппинг API→view, расчёт сумм, форматирование
│   ├── i18n/                             # ru.ts, en.ts, index.ts
│   ├── pages/                            # ShowcasePage.vue, OrderPage.vue
│   ├── styles/                           # tokens.css, base.css
│   ├── App.vue, main.ts, router.ts
├── public/favicon.svg
├── tests/order.test.ts                   # 15 тестов
├── Dockerfile, nginx.conf, docker-compose.yml, .dockerignore
├── dotnet-tools.json
├── package.json, vite.config.ts, tsconfig.json
└── README.md
```

### Сценарии, URL и действия

`state` в `/order` — это `publicId` заявки. Неизвестное или отсутствующее значение заменяется на `matching`, URL нормализуется. Для закрытой заявки добавьте `&token=<accessToken>`.

| URL | Сценарий | Обработка | Оплата | Позиции | Итог | Действие покупателя |
| --- | --- | --- | --- | --- | --- | --- |
| `/` | Витрина (данные из API) | — | — | — | — | переход в сценарии, сброс демо |
| `/order?state=received` | Заявка получена | `received` | Счёт не выставлен | 0 из 10 | — | нет |
| `/order?state=matching` | Подбираем товары (по умолчанию) | `matching` | Не оплачен | 9 из 10 | 131 786 ₽ | нет |
| `/order?state=offer` | Предложение готово | `offer` | Не оплачен | 10 из 10 | 136 366 ₽ | Подтвердить предложение |
| `/order?state=confirmed` | Ждём оплату | `offer` + подтверждено | Не оплачен | 10 из 10 | 136 366 ₽ | Оплатить счёт (учебно) |
| `/order?state=shipment` | Передано в отгрузку | `shipment` | Оплачен (учебно) | 10 из 10 | 136 366 ₽ | нет |
| `/order?state=shipped` | Отгружено | `shipped` | Оплачен (учебно) | 10 из 10 | 136 366 ₽ | нет |

- Кнопка **«Подтвердить предложение»** вызывает `POST /api/orders/{publicId}/confirm`. На сервере заявка остаётся на шаге `offer`, но получает `confirmed=true`, следующий экран — «Ждём оплату». URL не меняется: для заявки `offer` это по-прежнему `/order?state=offer`.
- Кнопка **«Оплатить счёт (учебно)»** вызывает `POST /api/orders/{publicId}/pay`: счёт помечается оплаченным, создаётся запись платежа, заявка переходит на шаг `shipment`. Реальные деньги не списываются.
- Оба действия отправляют уникальный `Idempotency-Key` и сохраняются в PostgreSQL, поэтому переживают перезагрузку страницы и открытие в другом браузере.
- Сброс демо на витрине вызывает `POST /api/demo/reset` и пересоздаёт шесть исходных состояний.
- `matching` — частичный счёт на 9 оценённых позиций; `offer` и далее — полный на 10 позиций (демо-позиция № 10).

### API

Базовый URL в Compose: `http://127.0.0.1:8080`. Ошибки возвращаются как `application/problem+json` (RFC 7807) с полями `title`, `detail`, `status`; валидация модели — `400` с `errors`.

| Метод и путь | Доступ | Назначение |
| --- | --- | --- |
| `GET /api/orders/{publicId}` | демо или `X-Order-Token` / `?token=` | Текущее состояние заявки: этап, оплата, подтверждение, действие, позиции, итог, плательщик, счёт, версия. |
| `POST /api/orders/{publicId}/confirm` | демо или токен заказа | Подтвердить предложение `offer → offer + confirmed`. Поддерживает `Idempotency-Key`; повтор безопасен; недоступно вне `offer` — `409`. |
| `POST /api/orders/{publicId}/pay` | демо или токен заказа | Учебная оплата подтверждённого предложения: `confirmed → shipment`, счёт `paid`, платёж `succeeded`. `Idempotency-Key`; повторы безопасны; без подтверждения — `409`. |
| `GET /api/orders/{publicId}/invoice` | демо или токен заказа | PDF-счёт активной версии, генерируется на лету из снимка; `no-store`, `Content-Disposition: attachment`. Нет счёта — `409`. |
| `GET /api/demo/scenarios` | публично | Шесть демо-сценариев с актуальными статусами и итогами для витрины. |
| `POST /api/demo/reset` | публично при `Demo:PublicAccess=true`, иначе `X-Staff-Token` | Пересоздать шесть демо-заказов, удалить их платежи, аудит и записи идемпотентности. |
| `POST /api/staff/orders/{publicId}/matching/start` | `X-Staff-Token` | Взять заявку в подбор: `received → matching`. |
| `PUT /api/staff/orders/{publicId}/items/{lineNo}/match` | `X-Staff-Token` | Подобрать позицию: `supplierName`, `supplierSku`, `unitPriceKopecks` (≥ 1), `shippingEta`. Только на шаге `matching`. |
| `POST /api/staff/orders/{publicId}/offer/publish` | `X-Staff-Token` | Опубликовать оферту и выставить полный счёт: только когда все позиции подобраны, иначе `409`; `matching → offer`. Предыдущий активный счёт помечается `voided`. |
| `POST /api/staff/orders/{publicId}/shipment` | `X-Staff-Token` | Передать оплаченную подтверждённую заявку в отгрузку. Для уже оплаченной заявки на шаге `shipment` идемпотентно возвращает `200`. |
| `POST /api/staff/orders/{publicId}/ship` | `X-Staff-Token` | Отметить отгрузку: `shipment → shipped`. |
| `GET /health` | публично | Проверка API и подключения к БД: `{"status":"ok","database":"ok"}` или `503`. |
| `GET /swagger` | публично | Swagger UI и `/swagger/v1/swagger.json`; описания эндпоинтов на русском. |

Пример служебного сценария (после `POST /api/demo/reset`; в заявке `matching` ожидает позиция № 10):

```bash
STAFF=gector-demo-staff-token
BASE=http://127.0.0.1:8080

curl -X PUT "$BASE/api/staff/orders/matching/items/10/match" \
  -H "X-Staff-Token: $STAFF" -H 'Content-Type: application/json' \
  -d '{"supplierName":"Тройник ПВХ для наружной канализации DN160/110, 45°","supplierSku":"DEMO-010","unitPriceKopecks":114500,"shippingEta":"3-5 рабочих дней после оплаты"}'

curl -X POST "$BASE/api/staff/orders/matching/offer/publish" -H "X-Staff-Token: $STAFF"
curl -X POST "$BASE/api/orders/matching/confirm"
curl -X POST "$BASE/api/orders/matching/pay" -H 'Idempotency-Key: demo-pay-1'
curl -X POST "$BASE/api/staff/orders/matching/shipment" -H "X-Staff-Token: $STAFF"   # идемпотентно
curl -X POST "$BASE/api/staff/orders/matching/ship" -H "X-Staff-Token: $STAFF"
curl -X POST "$BASE/api/demo/reset"
```

Для заявки `received` перед подбором вызывается `POST /api/staff/orders/received/matching/start`.

### Статусы и переходы: логика

**Обработка заявки** — пять этапов языком покупателя:

1. **Заявка получена** — заявка поступила, подбор ещё не начался, счёт не выставлен.
2. **Подбираем товары** — сотрудники подбирают предложения поставщиков; часть позиций может быть оценена, часть ещё в работе.
3. **Предложение готово** — все позиции подобраны, сформированы предложение и счёт; покупателю нужно проверить состав, сроки и суммы и подтвердить предложение.
4. **Передано в отгрузку** — предложение подтверждено и оплачено, заказ собирается/передаётся на склад.
5. **Отгружено** — заказ отгружен, заявка выполнена.

Почему так:

- этапы отвечают на вопросы покупателя: «заявку получили?» → «что сейчас происходит?» → «что нужно от меня?» → «когда отправят?» → «всё готово?»;
- **подтверждение предложения** не создаёт отдельный этап обработки: заказ остаётся на шаге `offer`, меняется флаг `confirmed` и следующее действие покупателя (поэтому сценарий `confirmed` — это `offer + confirmed + unpaid` с действием `pay`);
- **оплата отделена от обработки:** у заявки два измерения — этап и статус счёта (`not_issued` → `unpaid` → `paid`). Частичный счёт на 9 позиций существует уже на шаге `matching`;
- **отмена** в основную цепочку не включена: это отдельная ветка с причиной и последствиями для оплаты/отгрузки.

Переходы на сервере:

```text
received ──(staff: matching/start)──▶ matching
matching ──(staff: items/{lineNo}/match; все позиции matched, offer/publish)──▶ offer
offer ──(buyer: confirm)──▶ offer + confirmed  (сценарий confirmed, действие pay)
confirmed ──(buyer: pay; учебная оплата)──▶ shipment (счёт paid, платёж succeeded)
shipment ──(staff: ship)──▶ shipped
```

Недопустимые переходы возвращают `409 Conflict` с `ProblemDetails`; повторные `confirm`/`pay` возвращают текущее состояние без дублирования платежей и аудита.

### Данные, суммы и счета

- Исходные файлы `brief.md`, `order.json`, `positions.csv`, `invoice-demo.pdf` лежат в корне и **не изменялись**. Бэкенд читает копию `backend/Seed/order.json` (тест проверяет её побайтовое совпадение с оригиналом).
- Валюта хранится в **копейках целыми числами** (`bigint`), сумма строки = количество × цена (с проверкой переполнения), итог считается на сервере только по позициям `matched`; клиент только отображает данные и форматирует их через `Intl.NumberFormat`.
- **9 подобранных позиций:** `13 178 600` копеек = **131 786 ₽**. Позиция № 10 (`Тройник DN160/110 45°`, 4 шт.) в исходных данных ожидает подбора: без цены и поставщика, не считается «0 ₽» и не входит в итог.
- **Демо-позиция № 10:** поставщик «Тройник ПВХ для наружной канализации DN160/110, 45°», артикул `DEMO-010`, цена `1 145 ₽`/шт., срок `3-5 рабочих дней после оплаты`. Сумма строки `4 580 ₽`, полный итог `13 636 600` копеек = **136 366 ₽**. Используется в сценариях `offer`, `confirmed`, `shipment`, `shipped` и при подборе позиции 10 через staff API.
- **Демо-заказы при старте:** создаются шесть заказов (`received`, `matching`, `offer`, `confirmed`, `shipment`, `shipped`). Сид не перезаписывает уже изменённые демо-заказы; если каких-то ключей нет, они пересоздаются. Сброс демо удаляет только `is_demo = true` заказы вместе с их позициями, счетами, платежами, аудитом и записями идемпотентности, не затрагивая не-демо данные.
- **Счета PDF** генерируются `InvoicePdfService` из `invoices.snapshot_json` (неизменяемый снимок позиций и реквизитов на момент выставления) и шрифтов Noto Sans из `backend/Assets/Fonts/`:
  - частичный счёт на 9 позиций (131 786 ₽) — в `matching`, файл `Gector-Sale-schet-DEMO-853933.pdf`;
  - полный счёт на 10 позиций (136 366 ₽) — в `offer`/`confirmed`, файл `...-10-pozicii.pdf`;
  - оплаченный полный счёт — в `shipment`/`shipped`, файл `...-10-pozicii-oplachen.pdf`.
  - PDF одностраничный, A4, с встроенной кириллицей; генерируется на каждый запрос, не хранится в файловой системе. Исходный `invoice-demo.pdf` остаётся в корне как материал задания и статически не раздаётся.
- Реквизиты покупателя/плательщика вымышленные и помечены как учебные; счёт не предназначен для реальной оплаты.

### Развёртывание на VPS: Docker + nginx + HTTPS

Схема: `docker compose` поднимает PostgreSQL (том `pgdata`), API (внутренний порт 8080, healthcheck) и `gector-sale` — nginx со статикой, SPA fallback и проксированием `/api/`, `/swagger`, `/health`. Наружу публикуется только `127.0.0.1:8080`, перед ним — reverse proxy с автоматическим HTTPS. Подойдёт любой Linux VPS с Docker Engine и плагином Docker Compose.

1. **DNS:** направьте A- (и при необходимости AAAA-) запись домена, например `gector-sale.example.com`, на IP сервера. Дождитесь обновления DNS.

2. **Код, настройки и запуск:**

   ```bash
   git clone https://github.com/programistro/gector-sale.git
   cd gector-sale

   cat > .env <<'EOF'
   POSTGRES_PASSWORD=замените_на_длинный_пароль
   STAFF_TOKEN=замените_на_длинный_случайный_токен
   DEMO_PUBLIC_ACCESS=true
   EOF
   chmod 600 .env

   docker compose up -d --build

   # проверка на самом сервере
   curl -fsS http://127.0.0.1:8080/health
   curl -I http://127.0.0.1:8080/
   curl -I 'http://127.0.0.1:8080/order?state=offer'
   curl -s http://127.0.0.1:8080/api/demo/scenarios | head -c 200
   curl -sS -o /dev/null -w '%{http_code} %{content_type}\n' http://127.0.0.1:8080/api/orders/offer/invoice
   ```

   Ожидаемы `200 OK` для страниц, `/health` с `{"status":"ok","database":"ok"}`, `application/pdf` для счёта. `DEMO_PUBLIC_ACCESS=true` оставляет демо открытым без входа (требование задания); `false` закрывает демо-заказы и сброс токенами (`demo-token-<key>` для заказов и `STAFF_TOKEN` для сброса). Если порт 8080 занят, задайте `APP_PORT=8090` в `.env` и подставьте его ниже.

3. **HTTPS-прокси — вариант A, Caddy (проще всего, Let’s Encrypt автоматически):**

   ```bash
   sudo apt install -y debian-keyring debian-archive-keyring apt-transport-https curl
   curl -1sLf 'https://dl.cloudsmith.io/public/caddy/stable/gpg.key' \
     | sudo gpg --dearmor -o /usr/share/keyrings/caddy-stable-archive-keyring.gpg
   curl -1sLf 'https://dl.cloudsmith.io/public/caddy/stable/debian.deb.txt' \
     | sudo tee /etc/apt/sources.list.d/caddy-stable.list
   sudo apt update && sudo apt install -y caddy

   sudo tee /etc/caddy/Caddyfile > /dev/null <<'EOF'
   gector-sale.example.com {
       encode zstd gzip
       reverse_proxy 127.0.0.1:8080
   }
   EOF

   sudo systemctl reload caddy
   sudo ufw allow 80,443/tcp     # если используется ufw
   ```

   Замените `gector-sale.example.com` на свой домен. Проверка: `curl -I https://gector-sale.example.com/` и открытие страницы в браузере.

4. **HTTPS-прокси — вариант B, nginx + certbot:**

   ```nginx
   # /etc/nginx/sites-available/gector-sale
   server {
       listen 80;
       listen [::]:80;
       server_name gector-sale.example.com;
       location / {
           return 301 https://$host$request_uri;
       }
   }

   server {
       listen 443 ssl http2;
       listen [::]:443 ssl http2;
       server_name gector-sale.example.com;

       ssl_certificate     /etc/letsencrypt/live/gector-sale.example.com/fullchain.pem;
       ssl_certificate_key /etc/letsencrypt/live/gector-sale.example.com/privkey.pem;

       location / {
           proxy_pass http://127.0.0.1:8080;
           proxy_set_header Host $host;
           proxy_set_header X-Real-IP $remote_addr;
           proxy_set_header X-Forwarded-For $proxy_add_x_forwarded_for;
           proxy_set_header X-Forwarded-Proto $scheme;
       }
   }
   ```

   ```bash
   sudo ln -s /etc/nginx/sites-available/gector-sale /etc/nginx/sites-enabled/gector-sale
   sudo nginx -t
   sudo apt install -y certbot python3-certbot-nginx
   sudo certbot --nginx -d gector-sale.example.com
   sudo nginx -t && sudo systemctl reload nginx
   ```

5. **Обновление и обслуживание:**

   ```bash
   git pull
   docker compose up -d --build       # миграции применятся при старте API
   docker compose logs -f api gector-sale
   docker compose down                # остановить (данные в томе pgdata сохраняются)

   # резервная копия БД
   docker compose exec -T postgres pg_dump -U gector gector_sale > backup.sql
   ```

6. **После публикации** впишите фактический HTTPS-адрес в начало этого README (блок «Демо (HTTPS)») и проверьте витрину, все шесть сценариев, подтверждение/оплату, сброс демо, скачивание PDF и `/swagger`.

### Ограничения прототипа

- **Демо-уровень безопасности:** нет личных кабинетов и ролей, staff-доступ — один общий токен в конфиге, публичный сброс демо доступен без авторизации при `Demo:PublicAccess=true`, нет rate limiting, блокировки перебора, CSRF-защиты и ротации токенов. Для продакшена нужны SSO/роли, менеджмент секретов, HTTPS и ограничение доступа к `/swagger` и staff API.
- **Оплата учебная:** платёжный провайдер, вебхуки, возвраты и закрывающие документы не подключены; платёж создаётся с `provider = training` и статусом `succeeded`.
- **Одна заявка на демо-сценарий:** шесть фиксированных демо-заказов с номером 853933; создания произвольных заказов и редактирования заявки через API нет. Позиция № 10 в сценариях 10 из 10 — демонстрационная; итог 136 366 ₽ относится только к ним.
- **Конкурентность:** есть счётчик `version` и транзакции, но нет оптимистичных блокировок и нагрузочного тестирования; возможны гонки при одновременных запросах с одинаковым `Idempotency-Key`. Для учебного демо этого достаточно.
- **Аудит** пишется в `audit_entries` (актор `buyer`/`staff`, действие, JSON-детали), но API для чтения аудита и admin-UI нет.
- Счета и реквизиты учебные, не являются бухгалтерскими документами; PDF не подписан ЭЦП.
- Нет отмены/возврата, чата с менеджером, уведомлений, истории версий оферты в интерфейсе.
- Интерфейс переведён на RU/EN, но товарные названия, реквизиты и PDF остаются на русском согласно исходным данным.
- Доступность проверена базово (семантика, клавиатура, фокус, контраст, адаптивность); полный аудит WCAG и тестирование во всех браузерах/скринридерах не проводились.
- Демо-URL в начале README — заглушка до публикации на VPS.

### Использование AI

При подготовке прототипа использовался AI-ассистент (coding agent): с его помощью написаны фронтенд, бэкенд ASP.NET Core, EF Core-модель и миграции, генерация PDF, тесты, Docker/nginx/Compose-конфигурация, интеграция фронтенда с API и этот README. Требования и рамки задания, выбор технологий и продуктовые решения (система статусов, разделение оплаты и обработки, сценарии, демо-позиция № 10, модель доступа и staff API) обсуждались и утверждались автором работы; результат проверялся запуском стека в Docker, браузерными сценариями, curl/Swagger-проверками API, юнит-тестами и production-сборкой. Автор понимает и может объяснить каждое решение в коде и README.

### Шрифты и лицензии

- **Manrope** — через npm-пакет `@fontsource-variable/manrope`, лицензия SIL Open Font License 1.1.
- **Noto Sans Regular/Bold** — скопированы из системного пакета `fonts-noto-core` для генерации PDF; лицензия SIL OFL 1.1, текст в `backend/Assets/Fonts/OFL.txt`, пояснение в `backend/Assets/Fonts/NOTICE.md`. TTF-файлы не модифицировались.
- **PDFsharp 6.5.1** — используется для генерации PDF-счетов на лету по лицензии **AGPL-3.0-only** (`PdfSharpLicense.SetAgplLicense()` в `InvoicePdfService`). Если AGPL не подходит для закрытого сервиса, перед использованием замените библиотеку или приобретите коммерческую лицензию PDFsharp; исходный код проекта открыт.
- Бренд **Gector Sale**, логотип, тексты и дизайн — вымышленные, созданы для учебного задания.

---

## English

### About

A complete training buyer cabinet for the fictional trading company **Gector Sale**: a Vue 3 + TypeScript SPA, a REST API on ASP.NET Core (.NET 11), and PostgreSQL. The buyer opens order No. 853933 and sees where processing stands, which items have been matched to supplier offers, how much they cost, which item is still pending, what action is needed next, and which invoice can be downloaded.

The demo opens via a direct HTTPS link **with no login or sign-up**: six demo orders are seeded into the database on first start. Offer confirmation and training payment update server state and survive page reloads; the “Reset demo” button on the showcase restores all six scenarios to their initial states.

Implemented:

- **ASP.NET Core + PostgreSQL backend:** controllers, Swagger/OpenAPI, EF Core migrations and seed applied on startup;
- **public buyer API:** fetch an order, confirm the offer, pay (training) with `Idempotency-Key`, download a PDF invoice generated on the fly;
- **showcase `/`** populated from the API, with loading/error states and a demo reset button;
- **order page `/order?state=...`** with processing stages, separate payment status, buyer action panel, and error/conflict handling;
- **server-side state machine:** `received → matching → offer → confirmed → shipment → shipped`, with transition validation and `409` conflicts;
- **idempotency and audit:** repeated confirm/pay calls are safe, idempotency-key conflicts return `409`, and every change is written to `audit_entries`;
- **on-the-fly PDF invoices** from an immutable invoice snapshot (`invoices.snapshot_json`), with Cyrillic rendered using embedded Noto Sans; files are not stored on disk or in a public directory;
- **staff API** protected by `X-Staff-Token`: match an item, publish the offer and invoice, hand to fulfilment, mark shipped (no admin UI);
- **10 line items** and the same training totals: 9 of 10 — **131 786 ₽**, all 10 — **136 366 ₽** (including demo item No. 10);
- **RU / EN** interface switch, responsive layout, keyboard accessibility;
- **Docker Compose:** `postgres` + `api` + `gector-sale` (nginx serving the SPA and proxying `/api/`, `/swagger`, `/health`).

### Stack and rationale

| Technology | Why |
| --- | --- |
| **Vue 3 + TypeScript + Vite** | A compact SPA; TypeScript models the API contract and domain strictly, and Vite provides a fast dev server and build. |
| **vue-router (history mode)** | Direct links `/order?state=...`; nginx serves `index.html` for SPA routes. |
| **vue-i18n** | Complete RU/EN UI copy, including loading and error states; the language is stored in `localStorage`. |
| **Custom CSS with custom properties** | Fully custom design with no heavy UI library; tokens live in `src/styles/tokens.css`, giving full control over mobile layout and long product names. |
| **Manrope (self-hosted)** | Loaded via `@fontsource-variable/manrope`, with no external CDN and no CSP/privacy issues. |
| **ASP.NET Core (.NET 11) + controllers** | Explicit REST contract, ProblemDetails errors, built-in DI, Swagger/OpenAPI, and a simple container startup. |
| **PostgreSQL 16 + EF Core 11 (Npgsql)** | Transactional relational storage for orders, invoices, payments, audit, and idempotency; migrations and seeds run at API startup. |
| **PDFsharp 6.5.1 + Noto Sans** | Valid PDF invoice generation on the fly from the invoice snapshot, with embedded Cyrillic fonts. PDFsharp is licensed under **AGPL-3.0-only** (see the licensing section). |
| **Vitest** | Frontend domain unit tests: totals, scenarios, API mapping, errors, formatting. |
| **Docker Compose + nginx** | Reproducible three-service stack: PostgreSQL, API, and nginx with static files and reverse proxy. |

There is no separate backend automated test project (per the agreed scope); the API was verified manually via curl/Swagger and end-to-end flows, while the frontend is covered by 15 unit tests.

### Architecture and access

```text
browser → nginx (gector-sale:80) ──static──▶ /, /order
                           ├──/api/──────▶ api:8080 ──▶ postgres:5432
                           ├──/swagger───▶ api:8080
                           └──/health────▶ api:8080
```

- **Demo orders** (`is_demo = true`) use keys `received`, `matching`, `offer`, `confirmed`, `shipment`, `shipped` and tokens `demo-token-<key>`. With `Demo:PublicAccess=true` (default) they require no token, so the demo works via a direct link.
- **Non-demo orders**, and demo orders when `Demo:PublicAccess=false`, require the order access token: `X-Order-Token` header or `?token=` query parameter. Token comparison is constant-time.
- The frontend reads `token` from the query string (`/order?state=<publicId>&token=<accessToken>`), forwards it as `X-Order-Token`, and appends it to the PDF link.
- **Staff API** `/api/staff/*` is protected by a shared `X-Staff-Token` (`Staff:Token`, default `gector-demo-staff-token`). This is demo-grade: no users, roles, or admin UI.
- `POST /api/demo/reset` is public when `Demo:PublicAccess=true`; in closed demo mode it requires `X-Staff-Token`.
- All `/api` responses carry `Cache-Control: no-store`; PDFs also send `Content-Disposition: attachment`. Swagger is available at `/swagger` (nginx relaxes CSP only there; the SPA keeps a strict CSP).

### Local development

#### Option 1: the whole stack with Docker Compose (recommended)

Requires Docker Engine and the Docker Compose plugin.

```bash
docker compose up -d --build
# app:      http://127.0.0.1:8080
# Swagger:  http://127.0.0.1:8080/swagger
# health:   http://127.0.0.1:8080/health
docker compose logs -f api gector-sale
docker compose down
```

By default only `127.0.0.1:8080` is published; put an HTTPS reverse proxy in front. For direct network access (e.g. testing from another device), run `APP_BIND=0.0.0.0 APP_PORT=8080 docker compose up -d --build`.

Compose environment variables:

| Variable | Default | Purpose |
| --- | --- | --- |
| `POSTGRES_PASSWORD` | `gector_demo_password` | Password for PostgreSQL user `gector`; also used by the API. |
| `STAFF_TOKEN` | `gector-demo-staff-token` | Token for `/api/staff/*` and closed demo reset (`Staff:Token`). |
| `DEMO_PUBLIC_ACCESS` | `true` | Public tokenless access to demo orders (`Demo:PublicAccess`). |
| `APP_BIND` | `127.0.0.1` | Host bind address for nginx. |
| `APP_PORT` | `8080` | Host port for nginx. |

For production overrides create a `.env` next to `docker-compose.yml` (e.g. `POSTGRES_PASSWORD=...`, `STAFF_TOKEN=...`, `DEMO_PUBLIC_ACCESS=true`). `.env` is not committed.

#### Option 2: local development

Requires Node.js 20+ (Docker uses Node 22 LTS; tested on Node 22/26), .NET SDK 11, and PostgreSQL 16 (can run in a container).

Frontend:

```bash
npm ci
npm run dev            # http://127.0.0.1:5173, /api proxied to 127.0.0.1:8081
npm test               # Vitest, 15 tests
npm run build          # type-check + production build into dist/
npm run preview        # preview build: http://127.0.0.1:4173
```

Override the dev proxy target with `VITE_API_PROXY_TARGET` (default `http://127.0.0.1:8081`). Without a running API, pages show the error state with a Retry button.

Backend:

```bash
# development PostgreSQL (port 5433 to avoid a system 5432)
docker run --name gector-pg-dev -d --rm \
  -e POSTGRES_DB=gector_sale -e POSTGRES_USER=gector \
  -e POSTGRES_PASSWORD=gector_demo_password \
  -p 127.0.0.1:5433:5432 postgres:16

# API: migrations and the six demo orders are applied on startup
ConnectionStrings__Default='Host=127.0.0.1;Port=5433;Database=gector_sale;Username=gector;Password=gector_demo_password' \
ASPNETCORE_URLS='http://127.0.0.1:8081' \
dotnet run --project backend
```

The API is available at `http://127.0.0.1:8081`, Swagger at `http://127.0.0.1:8081/swagger`. For EF Core migrations: `dotnet tool restore`, then `dotnet ef migrations add <Name> --project backend` (local manifest `dotnet-tools.json`).

### Project structure

```text
.
├── brief.md, order.json, positions.csv, invoice-demo.pdf  # source materials, untouched
├── backend/
│   ├── Program.cs, appsettings.json, GectorSale.Api.csproj, Dockerfile
│   ├── Controllers/                      # OrdersController, DemoController, StaffController
│   ├── Contracts/                        # order DTOs and staff requests
│   ├── Domain/                           # states, exceptions, options, invoice snapshot
│   ├── Services/                         # workflow, access, idempotency, PDF, staff auth
│   ├── Data/                             # AppDbContext, entities, DemoSeeder, Migrations/
│   ├── Seed/order.json                   # exact copy of the source order.json (for seeding)
│   └── Assets/Fonts/                     # Noto Sans + OFL.txt + NOTICE.md
├── src/
│   ├── api/client.ts                     # fetch API client, errors, Idempotency-Key
│   ├── state/orderMeta.ts                # current order number for header/showcase
│   ├── components/                       # header, stepper, items, summary, buyer details, action panel
│   ├── domain/                           # types, API→view mapping, totals, formatting
│   ├── i18n/                             # ru.ts, en.ts, index.ts
│   ├── pages/                            # ShowcasePage.vue, OrderPage.vue
│   ├── styles/                           # tokens.css, base.css
│   ├── App.vue, main.ts, router.ts
├── public/favicon.svg
├── tests/order.test.ts                   # 15 tests
├── Dockerfile, nginx.conf, docker-compose.yml, .dockerignore
├── dotnet-tools.json
├── package.json, vite.config.ts, tsconfig.json
└── README.md
```

### Scenarios, URLs, and actions

`state` in `/order` is the order’s `publicId`. A missing or unknown value falls back to `matching` and the URL is normalised. For a closed order append `&token=<accessToken>`.

| URL | Scenario | Processing | Payment | Items | Total | Buyer action |
| --- | --- | --- | --- | --- | --- | --- |
| `/` | Showcase (live API data) | — | — | — | — | open scenarios, reset demo |
| `/order?state=received` | Request received | `received` | Invoice not issued | 0 of 10 | — | none |
| `/order?state=matching` | Matching items (default) | `matching` | Unpaid | 9 of 10 | 131 786 ₽ | none |
| `/order?state=offer` | Offer ready | `offer` | Unpaid | 10 of 10 | 136 366 ₽ | Confirm offer |
| `/order?state=confirmed` | Awaiting payment | `offer` + confirmed | Unpaid | 10 of 10 | 136 366 ₽ | Pay invoice (training) |
| `/order?state=shipment` | Handed to fulfilment | `shipment` | Paid (training) | 10 of 10 | 136 366 ₽ | none |
| `/order?state=shipped` | Shipped | `shipped` | Paid (training) | 10 of 10 | 136 366 ₽ | none |

- **“Confirm offer”** calls `POST /api/orders/{publicId}/confirm`. The order stays on step `offer` but gains `confirmed=true`; the next screen is “Awaiting payment”. The URL does not change: the `offer` order remains at `/order?state=offer`.
- **“Pay invoice (training)”** calls `POST /api/orders/{publicId}/pay`: the invoice becomes paid, a payment record is created, and the order moves to step `shipment`. No real money is charged.
- Both actions send a unique `Idempotency-Key` and persist in PostgreSQL, so they survive reloads and opening the page in another browser.
- The showcase reset button calls `POST /api/demo/reset` and recreates the six initial states.
- `matching` has a partial invoice for 9 matched items; `offer` and later have the full 10-item invoice (demo item No. 10).

### API

Base URL in Compose: `http://127.0.0.1:8080`. Errors use `application/problem+json` (RFC 7807) with `title`, `detail`, `status`; model validation returns `400` with `errors`.

| Method and path | Access | Purpose |
| --- | --- | --- |
| `GET /api/orders/{publicId}` | demo or `X-Order-Token` / `?token=` | Current order view: step, payment, confirmation, action, items, total, payer, invoice, version. |
| `POST /api/orders/{publicId}/confirm` | demo or order token | Confirm offer `offer → offer + confirmed`. Accepts `Idempotency-Key`; repeats are safe; unavailable outside `offer` — `409`. |
| `POST /api/orders/{publicId}/pay` | demo or order token | Training payment of a confirmed offer: `confirmed → shipment`, invoice `paid`, payment `succeeded`. `Idempotency-Key`; repeats safe; unconfirmed — `409`. |
| `GET /api/orders/{publicId}/invoice` | demo or order token | PDF invoice of the active version, generated on the fly from the snapshot; `no-store`, `Content-Disposition: attachment`. No invoice — `409`. |
| `GET /api/demo/scenarios` | public | Six demo scenarios with live statuses and totals for the showcase. |
| `POST /api/demo/reset` | public when `Demo:PublicAccess=true`, otherwise `X-Staff-Token` | Recreate the six demo orders; remove their payments, audit, and idempotency records. |
| `POST /api/staff/orders/{publicId}/matching/start` | `X-Staff-Token` | Start matching: `received → matching`. |
| `PUT /api/staff/orders/{publicId}/items/{lineNo}/match` | `X-Staff-Token` | Match an item: `supplierName`, `supplierSku`, `unitPriceKopecks` (≥ 1), `shippingEta`. Only on `matching`. |
| `POST /api/staff/orders/{publicId}/offer/publish` | `X-Staff-Token` | Publish the offer and issue the full invoice: all items must be matched, otherwise `409`; `matching → offer`. The previous active invoice is marked `voided`. |
| `POST /api/staff/orders/{publicId}/shipment` | `X-Staff-Token` | Hand a confirmed, paid order to fulfilment. For a paid order already at `shipment`, idempotently returns `200`. |
| `POST /api/staff/orders/{publicId}/ship` | `X-Staff-Token` | Mark shipped: `shipment → shipped`. |
| `GET /health` | public | API and DB connectivity check: `{"status":"ok","database":"ok"}` or `503`. |
| `GET /swagger` | public | Swagger UI and `/swagger/v1/swagger.json`; endpoint descriptions are in Russian. |

Staff flow example (after `POST /api/demo/reset`; the `matching` order has pending item No. 10):

```bash
STAFF=gector-demo-staff-token
BASE=http://127.0.0.1:8080

curl -X PUT "$BASE/api/staff/orders/matching/items/10/match" \
  -H "X-Staff-Token: $STAFF" -H 'Content-Type: application/json' \
  -d '{"supplierName":"Тройник ПВХ для наружной канализации DN160/110, 45°","supplierSku":"DEMO-010","unitPriceKopecks":114500,"shippingEta":"3-5 рабочих дней после оплаты"}'

curl -X POST "$BASE/api/staff/orders/matching/offer/publish" -H "X-Staff-Token: $STAFF"
curl -X POST "$BASE/api/orders/matching/confirm"
curl -X POST "$BASE/api/orders/matching/pay" -H 'Idempotency-Key: demo-pay-1'
curl -X POST "$BASE/api/staff/orders/matching/shipment" -H "X-Staff-Token: $STAFF"   # idempotent
curl -X POST "$BASE/api/staff/orders/matching/ship" -H "X-Staff-Token: $STAFF"
curl -X POST "$BASE/api/demo/reset"
```

For the `received` order, call `POST /api/staff/orders/received/matching/start` before matching.

### Statuses and transitions: rationale

**Processing** has five buyer-facing stages:

1. **Request received** — the request has arrived; matching has not started and no invoice exists.
2. **Matching items** — staff match supplier offers; some items may already be priced while others are still in progress.
3. **Offer ready** — every item is matched and the offer and invoice are prepared; the buyer reviews items, ETAs, and amounts and confirms the offer.
4. **Handed to fulfilment** — the offer is confirmed and paid; the order is assembled/handed to the warehouse.
5. **Shipped** — the order has shipped and the request is complete.

Why:

- the stages answer the buyer’s questions: “did you receive it?” → “what is happening now?” → “what do I need to do?” → “when will it ship?” → “is it done?”;
- **offer confirmation** is not a separate processing stage: the order remains on `offer`, while the `confirmed` flag and the next buyer action change (hence scenario `confirmed` = `offer + confirmed + unpaid` with action `pay`);
- **payment is separate from processing:** an order has two dimensions — processing step and invoice status (`not_issued` → `unpaid` → `paid`). A partial invoice for 9 items already exists during `matching`;
- **cancellation** is not part of the main flow: it is a separate branch with a reason and payment/fulfilment consequences.

Server transitions:

```text
received ──(staff: matching/start)──▶ matching
matching ──(staff: items/{lineNo}/match; all matched, offer/publish)──▶ offer
offer ──(buyer: confirm)──▶ offer + confirmed  (scenario confirmed, action pay)
confirmed ──(buyer: pay; training payment)──▶ shipment (invoice paid, payment succeeded)
shipment ──(staff: ship)──▶ shipped
```

Invalid transitions return `409 Conflict` with `ProblemDetails`; repeated `confirm`/`pay` calls return the current state without duplicating payments or audit entries.

### Data, totals, and invoices

- Source files `brief.md`, `order.json`, `positions.csv`, and `invoice-demo.pdf` live in the repo root and were **not modified**. The backend reads a copy at `backend/Seed/order.json` (a test asserts byte-for-byte equality with the original).
- Money is stored as **integer kopecks** (`bigint`), line total = quantity × unit price (checked for overflow), and the server computes the total over `matched` items only; the client only renders data and formats it via `Intl.NumberFormat`.
- **9 matched items:** `13 178 600` kopecks = **131 786 ₽**. Item No. 10 (`Тройник DN160/110 45°`, 4 pcs) is pending in the source data: no price or supplier, never shown as “0 ₽”, excluded from the total.
- **Demo item No. 10:** supplier “Тройник ПВХ для наружной канализации DN160/110, 45°”, SKU `DEMO-010`, price `1 145 ₽`/pc, ETA `3-5 рабочих дней после оплаты`. Line total `4 580 ₽`, full total `13 636 600` kopecks = **136 366 ₽**. Used in `offer`, `confirmed`, `shipment`, `shipped`, and when matching item 10 via the staff API.
- **Demo seed on startup:** six orders are created (`received`, `matching`, `offer`, `confirmed`, `shipment`, `shipped`). Seeding does not overwrite already modified demo orders; missing keys are recreated. Demo reset deletes only `is_demo = true` orders with their items, invoices, payments, audit, and idempotency records, leaving non-demo data intact.
- **PDF invoices** are generated by `InvoicePdfService` from `invoices.snapshot_json` (an immutable snapshot of items and payer details at issue time) and Noto Sans fonts in `backend/Assets/Fonts/`:
  - partial 9-item invoice (131 786 ₽) in `matching`, filename `Gector-Sale-schet-DEMO-853933.pdf`;
  - full 10-item invoice (136 366 ₽) in `offer`/`confirmed`, filename `...-10-pozicii.pdf`;
  - paid full invoice in `shipment`/`shipped`, filename `...-10-pozicii-oplachen.pdf`.
  - one-page A4 PDF with embedded Cyrillic; generated per request and never stored on disk. The original `invoice-demo.pdf` stays in the root as assignment material and is not served statically.
- Buyer/payer details are fictional and marked as training data; the invoice is not intended for real payment.

### Deploying to a VPS: Docker + nginx + HTTPS

`docker compose` runs PostgreSQL (volume `pgdata`), the API (internal port 8080, healthcheck), and `gector-sale` — nginx with static files, SPA fallback, and proxying for `/api/`, `/swagger`, `/health`. Only `127.0.0.1:8080` is published; an HTTPS reverse proxy sits in front. Any Linux VPS with Docker Engine and the Docker Compose plugin will do.

1. **DNS:** point an A (and optionally AAAA) record for your domain, e.g. `gector-sale.example.com`, at the server IP and wait for propagation.

2. **Code, settings, and launch:**

   ```bash
   git clone https://github.com/programistro/gector-sale.git
   cd gector-sale

   cat > .env <<'EOF'
   POSTGRES_PASSWORD=replace_with_a_long_password
   STAFF_TOKEN=replace_with_a_long_random_token
   DEMO_PUBLIC_ACCESS=true
   EOF
   chmod 600 .env

   docker compose up -d --build

   # verify on the server
   curl -fsS http://127.0.0.1:8080/health
   curl -I http://127.0.0.1:8080/
   curl -I 'http://127.0.0.1:8080/order?state=offer'
   curl -s http://127.0.0.1:8080/api/demo/scenarios | head -c 200
   curl -sS -o /dev/null -w '%{http_code} %{content_type}\n' http://127.0.0.1:8080/api/orders/offer/invoice
   ```

   Expect `200 OK` for pages, `{"status":"ok","database":"ok"}` for `/health`, and `application/pdf` for the invoice. `DEMO_PUBLIC_ACCESS=true` keeps the demo open without login (assignment requirement); `false` locks demo orders and reset behind tokens (`demo-token-<key>` for orders and `STAFF_TOKEN` for reset). If port 8080 is taken, set `APP_PORT=8090` in `.env` and update the proxy accordingly.

3. **HTTPS proxy — option A, Caddy (simplest; automatic Let’s Encrypt):**

   ```bash
   sudo apt install -y debian-keyring debian-archive-keyring apt-transport-https curl
   curl -1sLf 'https://dl.cloudsmith.io/public/caddy/stable/gpg.key' \
     | sudo gpg --dearmor -o /usr/share/keyrings/caddy-stable-archive-keyring.gpg
   curl -1sLf 'https://dl.cloudsmith.io/public/caddy/stable/debian.deb.txt' \
     | sudo tee /etc/apt/sources.list.d/caddy-stable.list
   sudo apt update && sudo apt install -y caddy

   sudo tee /etc/caddy/Caddyfile > /dev/null <<'EOF'
   gector-sale.example.com {
       encode zstd gzip
       reverse_proxy 127.0.0.1:8080
   }
   EOF

   sudo systemctl reload caddy
   sudo ufw allow 80,443/tcp     # if using ufw
   ```

   Replace `gector-sale.example.com` with your domain. Verify with `curl -I https://gector-sale.example.com/` and by opening the page in a browser.

4. **HTTPS proxy — option B, nginx + certbot:**

   ```nginx
   # /etc/nginx/sites-available/gector-sale
   server {
       listen 80;
       listen [::]:80;
       server_name gector-sale.example.com;
       location / {
           return 301 https://$host$request_uri;
       }
   }

   server {
       listen 443 ssl http2;
       listen [::]:443 ssl http2;
       server_name gector-sale.example.com;

       ssl_certificate     /etc/letsencrypt/live/gector-sale.example.com/fullchain.pem;
       ssl_certificate_key /etc/letsencrypt/live/gector-sale.example.com/privkey.pem;

       location / {
           proxy_pass http://127.0.0.1:8080;
           proxy_set_header Host $host;
           proxy_set_header X-Real-IP $remote_addr;
           proxy_set_header X-Forwarded-For $proxy_add_x_forwarded_for;
           proxy_set_header X-Forwarded-Proto $scheme;
       }
   }
   ```

   ```bash
   sudo ln -s /etc/nginx/sites-available/gector-sale /etc/nginx/sites-enabled/gector-sale
   sudo nginx -t
   sudo apt install -y certbot python3-certbot-nginx
   sudo certbot --nginx -d gector-sale.example.com
   sudo nginx -t && sudo systemctl reload nginx
   ```

5. **Updates and maintenance:**

   ```bash
   git pull
   docker compose up -d --build       # migrations apply at API startup
   docker compose logs -f api gector-sale
   docker compose down                # stop (data stays in the pgdata volume)

   # database backup
   docker compose exec -T postgres pg_dump -U gector gector_sale > backup.sql
   ```

6. **After deployment**, put the actual HTTPS URL into the “Demo (HTTPS)” block at the top of this README and verify the showcase, all six scenarios, confirm/pay, demo reset, PDF downloads, and `/swagger`.

### Prototype limitations

- **Demo-grade security:** no user accounts or roles; staff access uses one shared token from config; public demo reset is unauthenticated when `Demo:PublicAccess=true`; no rate limiting, brute-force protection, CSRF protection, or token rotation. Production needs SSO/roles, secret management, HTTPS, and restricting `/swagger` and the staff API.
- **Training payment only:** no payment provider, webhooks, refunds, or closing documents; the payment record uses `provider = training` and status `succeeded`.
- **One order per demo scenario:** six fixed demo orders sharing number 853933; there is no API to create arbitrary orders or edit an order. Item No. 10 in 10-of-10 states is demo data; the 136 366 ₽ total applies only there.
- **Concurrency:** there is a `version` counter and transactions, but no optimistic locking or load testing; simultaneous requests with the same `Idempotency-Key` can race. This is acceptable for the training demo.
- **Audit** is written to `audit_entries` (actor `buyer`/`staff`, action, JSON details), but there is no audit read API or admin UI.
- Invoices and details are training data, not accounting documents; PDFs are not digitally signed.
- No cancellation/refunds, manager chat, notifications, or offer version history in the UI.
- Product names, buyer details, and PDFs remain Russian per the source data even when the UI is in English.
- Accessibility received basic checks (semantics, keyboard, focus, contrast, responsiveness); a full WCAG audit and testing across all browsers/screen readers were not performed.
- The demo URL at the top of this README is a placeholder until the VPS deployment is done.

### AI usage

An AI assistant (coding agent) was used to prepare this prototype: frontend, ASP.NET Core backend, EF Core model and migrations, PDF generation, tests, Docker/nginx/Compose configuration, frontend–API integration, and this README. Requirements and scope, technology choices, and product decisions (status system, separation of payment and processing, scenarios, demo item No. 10, access model, and staff API) were discussed and approved by the author; the result was verified by running the Docker stack, browser flows, curl/Swagger API checks, unit tests, and a production build. The author understands and can explain every decision in the code and this README.

### Fonts and licenses

- **Manrope** — via the `@fontsource-variable/manrope` npm package, SIL Open Font License 1.1.
- **Noto Sans Regular/Bold** — copied from the system `fonts-noto-core` package for PDF generation; SIL OFL 1.1, license text in `backend/Assets/Fonts/OFL.txt`, notice in `backend/Assets/Fonts/NOTICE.md`. The TTF files are unmodified.
- **PDFsharp 6.5.1** — generates PDF invoices on the fly under the **AGPL-3.0-only** license (`PdfSharpLicense.SetAgplLicense()` in `InvoicePdfService`). If AGPL is unsuitable for a closed-source service, replace the library or buy a commercial PDFsharp license before use; this project is open source.
- The **Gector Sale** brand, logo, copy, and design are fictional and created for this test assignment.
