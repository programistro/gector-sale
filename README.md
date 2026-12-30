# Gector Sale — кабинет покупателя / Buyer Cabinet

[Русский](#русский) · [English](#english)

> **Демо (HTTPS):** `https://<ваш-домен>` — укажите адрес после публикации на VPS (см. [«Публикация на VPS»](#публикация-на-vps-docker--nginx--https)).
> **Репозиторий:** https://github.com/programistro/gector-sale
>
> **Demo (HTTPS):** `https://<your-domain>` — fill in the address after deploying to your VPS (see [“Deploying to a VPS”](#deploying-to-a-vps-docker--nginx--https)).

---

## Русский

### О проекте

Фронтенд-прототип кабинета покупателя для вымышленной торговой компании **Gector Sale**. Покупатель открывает заявку № 853933 и видит: на каком этапе обработка, что уже подобрано у поставщиков, сколько это стоит, какая позиция ещё ждёт подбора, что нужно сделать дальше и какой счёт можно скачать.

Прототип статический: бэкенда и интеграций нет, данные и действия покупателя (подтверждение предложения, учебная оплата) воспроизводятся на клиенте. Вход не требуется — демо открывается по прямой HTTPS-ссылке.

Что реализовано:

- отдельная страница-витрина `/` с шестью сценариями и пояснением логики;
- страница заявки `/order?state=...` с этапами обработки, отдельным статусом оплаты и блоком действия покупателя;
- 10 товарных позиций: связь «позиция клиента → предложение поставщика», количество, единица, цена, сумма по строке, срок отгрузки; ожидающая позиция не считается бесплатной и не входит в итог;
- итог по оценённым позициям — **131 786 ₽** (9 из 10), после подбора всех позиций — **136 366 ₽** (10 из 10, с мок-позицией № 10);
- рабочее скачивание PDF-счёта для каждого состояния, где счёт уже выставлен;
- переключение языка интерфейса **RU / EN** (товарные данные и документы остаются на русском, как в исходных материалах);
- адаптивная вёрстка для компьютера и телефона, доступность с клавиатуры, фокус-стили, семантическая разметка;
- Docker + nginx для публикации на собственном VPS.

### Стек и почему он выбран

| Технология | Зачем |
| --- | --- |
| **Vue 3 + TypeScript + Vite** | Небольшое SPA с состоянием, производным от URL и данных сценария. Vue даёт компактный компонентный код, TypeScript — строгие модели предметной области (позиции, статусы, оплата, счета), Vite — быстрый старт и сборку. |
| **vue-router (history mode)** | Прямые ссылки на сценарии `/order?state=offer`; nginx отдаёт `index.html` для SPA-маршрутов. |
| **vue-i18n** | Полноценные RU/EN тексты интерфейса без самодельного словаря; язык сохраняется в `localStorage`, `lang` документа обновляется. |
| **Свой CSS на custom properties** | Дизайн полностью авторский; токены цветов/отступов/радиусов в `src/styles/tokens.css`, без тяжёлой UI-библиотеки. Меньше зависимостей, полный контроль над иерархией, длинными названиями и мобильной вёрсткой. |
| **Manrope (self-hosted)** | Подключён через `@fontsource-variable/manrope`, без внешних CDN и проблем с CSP/приватностью. |
| **Vitest** | Юнит-тесты предметной логики: суммы в копейках, сценарии, переходы, форматирование, наличие и валидность PDF. |
| **pdf-lib + fontkit + Noto Sans** | Генерация учебных PDF-счетов на 10 позиций для сценариев, где исходного 9-позиционного счёта недостаточно. Используются только на этапе подготовки файлов, в клиентский бандл не попадают. |
| **Docker + nginx** | Воспроизводимая публикация статики: multi-stage сборка, SPA fallback, кэширование, security-заголовки и CSP. |

Без Pinia и без UI-кита: состояние в прототипе полностью выводится из сценария и query-параметра, а библиотека компонентов не нужна для кастомного дизайна.

### Локальный запуск

Требуется Node.js 20+ (в Docker используется Node 22 LTS). Проверено на Node 22/26.

```bash
npm ci                                  # установка зависимостей по package-lock.json
npm run dev                             # dev-сервер: http://localhost:5173
npm run build                           # проверка типов + production-сборка в dist/
npm run preview                         # предпросмотр сборки: http://localhost:4173
npm test                                # Vitest, 16 тестов
npm run generate:invoices               # пересобрать PDF-счета на 10 позиций
```

Docker локально:

```bash
docker compose up -d --build            # http://127.0.0.1:8080
docker compose logs -f gector-sale
docker compose down
```

По умолчанию контейнер слушает только `127.0.0.1:8080`, чтобы наружу его отдавал reverse proxy с HTTPS. Для прямого доступа из сети (например, для проверки на другом устройстве) задайте `APP_BIND=0.0.0.0 APP_PORT=8080 docker compose up -d --build`.

### Структура проекта

```text
.
├── brief.md, order.json, positions.csv, invoice-demo.pdf  # исходные материалы, не изменялись
├── public/
│   ├── favicon.svg
│   └── materials/                       # учебные PDF-счета
├── scripts/
│   ├── generate-invoices.mjs            # генерация счетов на 10 позиций
│   └── fonts/                           # Noto Sans + OFL.txt + NOTICE.md
├── src/
│   ├── components/                      # шапка, статус-степпер, позиции, итог, реквизиты, панель действия
│   ├── data/order.json                  # рабочая копия исходного order.json
│   ├── domain/                          # типы, расчёт сумм, сценарии, форматирование
│   ├── i18n/                            # ru.ts, en.ts, index.ts
│   ├── pages/                           # ShowcasePage.vue, OrderPage.vue
│   ├── styles/                          # tokens.css, base.css
│   ├── App.vue, main.ts, router.ts
├── tests/order.test.ts                  # 16 тестов
├── Dockerfile, nginx.conf, docker-compose.yml, .dockerignore
├── package.json, vite.config.ts, tsconfig.json
└── README.md
```

### Сценарии и URL

Страница `/` — витрина со всеми сценариями; `/order` без параметра или с неизвестным `state` открывает `matching` и нормализует URL.

| URL | Сценарий | Обработка | Оплата | Позиции | Итог | Действие покупателя |
| --- | --- | --- | --- | --- | --- | --- |
| `/` | Витрина | — | — | — | — | переход в сценарии |
| `/order?state=received` | Заявка получена | `received` | Счёт не выставлен | 0 из 10 | — | нет |
| `/order?state=matching` | Подбираем товары (по умолчанию) | `matching` | Не оплачен | 9 из 10 | 131 786 ₽ | нет |
| `/order?state=offer` | Предложение готово | `offer` | Не оплачен | 10 из 10 | 136 366 ₽ | Подтвердить предложение |
| `/order?state=confirmed` | Ждём оплату | `offer` (подтверждено) | Не оплачен | 10 из 10 | 136 366 ₽ | Оплатить счёт (учебно) |
| `/order?state=shipment` | Передано в отгрузку | `shipment` | Оплачен (учебно) | 10 из 10 | 136 366 ₽ | нет |
| `/order?state=shipped` | Отгружено | `shipped` | Оплачен (учебно) | 10 из 10 | 136 366 ₽ | нет |

В `offer` кнопка **«Подтвердить предложение»** переводит в `confirmed` (этап обработки остаётся `offer`, появляется отметка о подтверждении и кнопка оплаты). В `confirmed` кнопка **«Оплатить счёт (учебно)»** переводит в `shipment` с оплаченным счётом. Переходы происходят мгновенно на клиенте и не сохраняются на сервере; сумму и состав заказа они не меняют.

### Статусы и переходы: логика

**Обработка заявки** — пять этапов, сформулированных языком покупателя:

1. **Заявка получена** — заявка поступила в компанию, подбор ещё не начался, счёт не выставлен.
2. **Подбираем товары** — сотрудники подбирают предложения поставщиков; часть позиций может быть уже оценена, часть ещё в работе.
3. **Предложение готово** — все позиции подобраны, сформированы предложение и счёт; покупателю нужно проверить состав, сроки и суммы и подтвердить предложение.
4. **Передано в отгрузку** — предложение подтверждено и оплачено, заказ собирается/передаётся на склад.
5. **Отгружено** — заказ отгружен, заявка выполнена.

Почему именно так:

- Этапы отвечают на вопросы покупателя: «заявку получили?» → «что сейчас происходит?» → «что нужно от меня?» → «когда отправят?» → «всё готово?». Внутренние термины (резерв, комплектация, КП, реализация) не используются.
- **Отмена** не включена в основную цепочку: это исключительная ветка с причиной, подтверждением и последствиями для оплаты/отгрузки; для учебного сценария достаточно основного пути. В реальном продукте её стоит проектировать отдельно.
- **Подтверждение предложения** не создаёт отдельный этап обработки: заказ всё ещё на этапе «Предложение готово», но меняется состояние подтверждения и следующее действие покупателя. Поэтому в демо есть сценарий `confirmed` с тем же шагом `offer` и флагом подтверждения.
- **Оплата отделена от обработки.** У заявки два независимых измерения: этап обработки и статус счёта (`Счёт не выставлен` → `Не оплачен` → `Оплачен (учебно)`). Так интерфейс не смешивает «Предложение готово» и «Оплачено»: предложение может быть готово и не оплачено, а счёт на 9 подобранных позиций существует ещё на этапе подбора. В реальной системе успешная оплата по вебхуку переводит заявку в «Передано в отгрузку»; в прототипе это имитирует кнопка учебной оплаты.
- Счёт в `matching` — частичный, на 9 оценённых позиций (исходный `invoice-demo.pdf`, 131 786 ₽). В `offer` и далее — полный, на 10 позиций (136 366 ₽); в реальном бэкенде это была бы новая версия счёта с сохранением предыдущей.

Переходы:

```text
received ──(оператор начал подбор)──▶ matching
matching ──(все позиции оценены, счёт сформирован)──▶ offer
offer ──(покупатель подтвердил)──▶ offer + confirmed  [действие покупателя]
confirmed ──(оплата получена; в демо — учебная кнопка)──▶ shipment
shipment ──(заказ отгружен)──▶ shipped
```

### Данные, суммы и счета

- Исходные файлы `brief.md`, `order.json`, `positions.csv`, `invoice-demo.pdf` лежат в корне репозитория и **не изменялись**. Приложение импортирует рабочую копию `src/data/order.json`; тесты сверяют исходные данные и итог.
- Валюта хранится в **копейках целыми числами**, форматирование — через `Intl.NumberFormat` для RU/EN. Сумма строки = количество × цена; итог считается только по позициям со статусом `matched`.
- **9 подобранных позиций:** сумма `13 178 600` копеек = **131 786 ₽**. Позиция № 10 (`Тройник DN160/110 45°`, 4 шт.) в исходных данных ожидает подбора: у неё нет цены и поставщика, она явно помечена как ожидающая, не показывается как «0 ₽» и не входит в итог. Рядом с итогом поясняется, что он может измениться после подбора оставшейся позиции.
- **Мок для состояний 10 из 10:** чтобы показать полное предложение, счёт и последующие этапы, для позиции № 10 придуманы поставщик «Тройник ПВХ для наружной канализации DN160/110, 45°», артикул `DEMO-010`, цена `1 145 ₽`/шт., срок `3-5 рабочих дней после оплаты`. Сумма строки — `4 580 ₽`, полный итог — `13 636 600` копеек = **136 366 ₽**. Это демонстрационные данные, а не данные исходной заявки; они используются только в сценариях `offer`, `confirmed`, `shipment`, `shipped`.
- **PDF-счета:**
  - `public/materials/invoice-demo.pdf` — байтовая копия исходного `invoice-demo.pdf` (9 позиций, 131 786 ₽), используется в `matching`;
  - `public/materials/invoice-demo-10.pdf` — сгенерированный учебный счёт на 10 позиций (не оплачен), используется в `offer` и `confirmed`;
  - `public/materials/invoice-demo-10-paid.pdf` — тот же счёт с пометкой «оплачено (учебно)», используется в `shipment` и `shipped`.
  - Все три файла — валидные одностраничные PDF; ссылки имеют атрибут `download` с понятным именем файла. Пересборка: `npm run generate:invoices` (скрипт проверяет итог `13 636 600` копеек и не трогает исходный PDF).
- Реквизиты покупателя/плательщика в данных вымышленные и помечены как учебные; счёт не предназначен для оплаты.

### Публикация на VPS: Docker + nginx + HTTPS

Схема: контейнер `gector-sale` слушает `127.0.0.1:8080` (nginx внутри раздаёт собранную статику с SPA fallback, кэшированием и security-заголовками), снаружи его публикует reverse proxy с автоматическим HTTPS. Подойдёт любой VPS с Linux, Docker Engine и плагином Docker Compose.

1. **DNS:** направьте A- (и при необходимости AAAA-) запись домена, например `gector-sale.example.com`, на IP сервера. Дождитесь обновления DNS.

2. **Код и контейнер:**

   ```bash
   git clone https://github.com/programistro/gector-sale.git
   cd gector-sale
   docker compose up -d --build

   # проверка на самом сервере
   curl -I http://127.0.0.1:8080/
   curl -I http://127.0.0.1:8080/order?state=offer
   curl -I http://127.0.0.1:8080/materials/invoice-demo.pdf
   ```

   Ожидаемы `200 OK`, `text/html` для страниц и `application/pdf` для счёта. Если порт 8080 занят, задайте другой: `APP_PORT=8090 docker compose up -d --build` и подставьте его в конфиг proxy ниже.

3. **HTTPS-прокси — вариант A, Caddy (проще всего, сертификат Let’s Encrypt автоматически):**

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
   docker compose up -d --build
   docker compose logs -f gector-sale
   docker compose down          # остановить
   ```

6. **После публикации** впишите фактический HTTPS-адрес в начало этого README (блок «Демо (HTTPS)») и убедитесь, что открываются витрина, все шесть сценариев и скачивание PDF.

Статику из `dist/` можно разместить и на любом другом статическом хостинге с SPA fallback на `index.html`, но инструкция выше воспроизводит выбранный вариант «свой VPS + Docker + nginx».

### Предлагаемая архитектура бэкенда

В прототипе бэкенда нет; ниже — вариант, как превратить его в рабочий сервис, сохранив текущую модель экрана.

**Хранение (PostgreSQL):**

- `buyers` / `companies` — покупатели, реквизиты, контакты;
- `orders` — номер, покупатель, этап обработки (`received` / `matching` / `offer` / `shipment` / `shipped`), версия (`version` для оптимистичных блокировок), даты этапов;
- `order_items` — исходная строка клиента, подобранный товар поставщика (название, SKU, поставщик), количество, единица, цена и сумма в копейках, срок отгрузки, статус `pending` / `matched`;
- `offers` и `offer_items` — зафиксированные версии предложения (снимок цен и состава), статус подтверждения покупателем;
- `invoices` — номер, версия, `offer_id`, ключ PDF в объектном хранилище, количество позиций, сумма, статус (`issued`, `paid`, `void`);
- `payments` — платёж, провайдер, внешний id, сумма, статус, сырые вебхуки;
- `audit_log` — кто/когда/что изменил, старое и новое значение;
- `users`, `roles` — сотрудники и роли; `outbox` — события для писем/уведомлений.

**API (REST, например Fastify/NestJS + PostgreSQL):**

| Метод и путь | Назначение |
| --- | --- |
| `GET /api/orders/:publicId` | заявка глазами покупателя: этап, оплата, позиции, итог, доступные счета и действия |
| `POST /api/orders/:publicId/offer/confirm` | подтверждение предложения покупателем (идемпотентно) |
| `POST /api/orders/:publicId/invoices/:invoiceId/checkout` | создать ссылку на оплату у платёжного провайдера |
| `GET /api/orders/:publicId/invoices/:invoiceId/file` | короткоживущая подписанная ссылка на PDF |
| `POST /api/webhooks/payments` | вебхук провайдера: проверка подписи, идемпотентная обработка оплаты |
| `PATCH /api/staff/orders/:id/items/:itemId` | сотрудник привязывает товар поставщика, цену и срок |
| `POST /api/staff/orders/:id/offer/publish` | сформировать предложение и счёт, перевести в `offer` |
| `POST /api/staff/orders/:id/shipments` | передать в отгрузку / отметить отгрузку |

**Доступ и безопасность:**

- покупатель попадает в заявку по одноразовой magic-link / OTP-ссылке на email или телефон (либо после входа в личный кабинет); ссылка живёт ограниченное время;
- сотрудники — через корпоративный SSO, роли `manager`, `warehouse`, `finance`, `admin`; проверка прав и принадлежности заявки выполняется на сервере, а не только скрытием кнопок;
- публичный идентификатор заявки — UUID/непредсказуемый токен, а не только последовательный номер; rate limiting на авторизацию и скачивание;
- PDF-счета не лежат в публичном каталоге: только приватное объектное хранилище и подписанные URL с коротким TTL;
- все суммы — в копейках (`bigint`/целые), НДС и округление считаются на сервере, клиент только отображает.

**Статусная машина и согласованность:**

- переходы этапов проверяются на сервере по разрешённой таблице (например, нельзя отгрузить неоплаченный заказ или изменить подтверждённое предложение без новой версии);
- оплата — отдельное поле/сущность; вебхук провайдера переводит `confirmed` → `shipment` и помечает счёт оплаченным, повторные вебхуки безопасны благодаря идемпотентности и журналу событий;
- подтверждение предложения и оплата защищены `Idempotency-Key`, изменения — оптимистичной блокировкой по `version`;
- каждое изменение пишется в `audit_log`, а события для писем/SSE складываются в `outbox` (покупатель получает уведомление о смене статуса).

**Счета и платежи:**

- счёт генерируется сервером из неизменяемого снимка предложения (PDF-сервис на pdf-lib/шаблоне), хранится в S3-совместимом хранилище (S3/MinIO) с версиями; при изменении предложения старый счёт помечается `void`, создаётся новый;
- оплата — через hosted checkout российского провайдера (например, ЮKassa/CloudPayments/Точка); карточные данные не проходят через наш фронтенд и сервер;
- после оплаты счёт не перезаписывается: меняется только статус и при необходимости формируется закрывающий документ.

**Фронтенд:** текущий слой `src/domain/scenarios.ts` заменяется API-клиентом с тем же view-model (этап, оплата, позиции, счёт, действие). Обновления можно получать опросом или SSE/WebSocket; скачивание — по подписанной ссылке. Docker-образ фронтенда и nginx остаются прежними.

### Ограничения прототипа

- Нет бэкенда, авторизации и сохранения состояния: сценарий задаётся `?state=`, действия подтверждения/оплаты имитируются на клиенте и сбрасываются при переходе по прямой ссылке. Реальные деньги не списываются.
- Позиция № 10 в сценариях 10 из 10 — мок; итог 136 366 ₽ отличается от исходных 131 786 ₽ и относится только к демонстрационным состояниям.
- Счета и реквизиты учебные, не являются бухгалтерскими документами; PDF не подписан ЭЦП.
- Нет отмены/возврата, редактирования заявки, чата с менеджером, уведомлений, истории изменений и личного кабинета сотрудника.
- Интерфейс переведён на RU/EN, но товарные названия, реквизиты и PDF остаются на русском согласно исходным данным.
- Доступность проверена базово (семантика, клавиатура, фокус, контраст, адаптивность); полный аудит WCAG и тестирование во всех браузерах/скринридерах не проводились.
- Поддерживаются современные браузеры с `Intl.NumberFormat`, CSS custom properties и ES-модулями.
- Демо-URL в начале README — заглушка до публикации на VPS.

### Использование AI

При подготовке прототипа использовался AI-ассистент (coding agent): с его помощью написаны код компонентов и стилей, тексты RU/EN, скрипт генерации PDF, тесты, Docker/nginx-конфигурация и черновик этого README. Требования и рамки задания, выбор продуктовых решений (система статусов, разделение оплаты и обработки, сценарии, мок позиции № 10) обсуждались и утверждались автором работы; результат проверялся запуском приложения в браузере на десктопе и мобильной ширине, юнит-тестами, production-сборкой и прогоном Docker-контейнера. Автор понимает и может объяснить каждое решение в коде и README.

### Шрифты и лицензии

- **Manrope** — через npm-пакет `@fontsource-variable/manrope`, лицензия SIL Open Font License 1.1.
- **Noto Sans Regular/Bold** — скопированы из системного пакета `fonts-noto-core` для генерации PDF; лицензия SIL OFL 1.1, текст в `scripts/fonts/OFL.txt`, пояснение в `scripts/fonts/NOTICE.md`. Сами TTF-файлы не модифицировались.
- Бренд **Gector Sale**, логотип, тексты и дизайн — вымышленные, созданы для учебного задания.

---

## English

### About

A frontend prototype of the buyer cabinet for the fictional trading company **Gector Sale**. The buyer opens order No. 853933 and sees where processing stands, which items have been matched to supplier offers, how much they cost, which item is still pending, what action is needed next, and which invoice can be downloaded.

The prototype is static: there is no backend or integration, and buyer actions (offer confirmation, training payment) are simulated on the client. No login is required — the demo opens via a direct HTTPS link.

Implemented:

- a standalone showcase page at `/` with six scenarios and a short explanation of the model;
- the order page at `/order?state=...` with processing stages, a separate payment status, and a buyer action panel;
- 10 line items showing the link “buyer’s item → supplier offer”, quantity, unit, unit price, line total, and shipping ETA; the pending item is not shown as free and is excluded from the total;
- the matched-items total is **131 786 ₽** (9 of 10); once every item is matched it becomes **136 366 ₽** (10 of 10, using mock item No. 10);
- working PDF invoice downloads for every state where an invoice exists;
- **RU / EN** interface switch (product data and PDFs remain Russian, as in the source materials);
- responsive desktop/mobile layout, keyboard accessibility, focus styles, semantic markup;
- Docker + nginx for deployment on your own VPS.

### Stack and rationale

| Technology | Why |
| --- | --- |
| **Vue 3 + TypeScript + Vite** | A small SPA whose state derives from the URL and scenario data. Vue keeps components compact, TypeScript models the domain strictly (items, statuses, payment, invoices), and Vite provides a fast dev server and build. |
| **vue-router (history mode)** | Direct scenario links such as `/order?state=offer`; nginx serves `index.html` for SPA routes. |
| **vue-i18n** | Complete RU/EN UI copy without a hand-rolled dictionary; the language is stored in `localStorage` and the document `lang` attribute is updated. |
| **Custom CSS with custom properties** | Fully custom design; colour/spacing/radius tokens live in `src/styles/tokens.css`, with no heavy UI library. Fewer dependencies and full control over hierarchy, long product names, and mobile layout. |
| **Manrope (self-hosted)** | Loaded via `@fontsource-variable/manrope`, with no external CDN and no CSP/privacy issues. |
| **Vitest** | Unit tests for domain logic: integer-kopeck totals, scenarios, transitions, formatting, and PDF presence/validity. |
| **pdf-lib + fontkit + Noto Sans** | Generates 10-item training PDF invoices for states where the provided 9-item invoice is not enough. Used only when preparing assets, never shipped in the client bundle. |
| **Docker + nginx** | Reproducible static deployment: multi-stage build, SPA fallback, caching, security headers, and CSP. |

No Pinia and no UI kit: in the prototype all state is derived from the scenario and query parameter, and a component library is unnecessary for a custom design.

### Local development

Requires Node.js 20+ (Docker uses Node 22 LTS). Tested on Node 22/26.

```bash
npm ci                                  # install from package-lock.json
npm run dev                             # dev server: http://localhost:5173
npm run build                           # type-check + production build into dist/
npm run preview                         # preview build: http://localhost:4173
npm test                                # Vitest, 16 tests
npm run generate:invoices               # regenerate the 10-item PDF invoices
```

Local Docker:

```bash
docker compose up -d --build            # http://127.0.0.1:8080
docker compose logs -f gector-sale
docker compose down
```

By default the container binds only to `127.0.0.1:8080`, so an HTTPS reverse proxy can expose it publicly. For direct network access (e.g. testing from another device), run `APP_BIND=0.0.0.0 APP_PORT=8080 docker compose up -d --build`.

### Project structure

```text
.
├── brief.md, order.json, positions.csv, invoice-demo.pdf  # source materials, untouched
├── public/
│   ├── favicon.svg
│   └── materials/                       # training PDF invoices
├── scripts/
│   ├── generate-invoices.mjs            # 10-item invoice generator
│   └── fonts/                           # Noto Sans + OFL.txt + NOTICE.md
├── src/
│   ├── components/                      # header, status stepper, items, summary, buyer details, action panel
│   ├── data/order.json                  # working copy of the source order.json
│   ├── domain/                          # types, totals, scenarios, formatting
│   ├── i18n/                            # ru.ts, en.ts, index.ts
│   ├── pages/                           # ShowcasePage.vue, OrderPage.vue
│   ├── styles/                          # tokens.css, base.css
│   ├── App.vue, main.ts, router.ts
├── tests/order.test.ts                  # 16 tests
├── Dockerfile, nginx.conf, docker-compose.yml, .dockerignore
├── package.json, vite.config.ts, tsconfig.json
└── README.md
```

### Scenarios and URLs

`/` is the showcase with all scenarios; `/order` with no or an unknown `state` opens `matching` and normalises the URL.

| URL | Scenario | Processing | Payment | Items | Total | Buyer action |
| --- | --- | --- | --- | --- | --- | --- |
| `/` | Showcase | — | — | — | — | open a scenario |
| `/order?state=received` | Request received | `received` | Invoice not issued | 0 of 10 | — | none |
| `/order?state=matching` | Matching items (default) | `matching` | Unpaid | 9 of 10 | 131 786 ₽ | none |
| `/order?state=offer` | Offer ready | `offer` | Unpaid | 10 of 10 | 136 366 ₽ | Confirm offer |
| `/order?state=confirmed` | Awaiting payment | `offer` (confirmed) | Unpaid | 10 of 10 | 136 366 ₽ | Pay invoice (training) |
| `/order?state=shipment` | Handed to fulfilment | `shipment` | Paid (training) | 10 of 10 | 136 366 ₽ | none |
| `/order?state=shipped` | Shipped | `shipped` | Paid (training) | 10 of 10 | 136 366 ₽ | none |

In `offer`, **“Confirm offer”** moves to `confirmed` (the processing step stays `offer`, a confirmed mark appears, and the action becomes payment). In `confirmed`, **“Pay invoice (training)”** moves to `shipment` with a paid invoice. Transitions happen instantly on the client and are not persisted; neither action changes the items or amounts.

### Statuses and transitions: rationale

**Processing** has five buyer-facing stages:

1. **Request received** — the request has arrived, matching has not started, no invoice exists yet.
2. **Matching items** — staff are matching supplier offers; some items may already be priced while others are still in progress.
3. **Offer ready** — every item is matched, the offer and invoice are prepared; the buyer needs to review items, ETAs, and amounts and confirm the offer.
4. **Handed to fulfilment** — the offer is confirmed and paid; the order is being assembled/handed to the warehouse.
5. **Shipped** — the order has shipped and the request is complete.

Why this model:

- The stages answer the buyer’s questions: “did you receive it?” → “what is happening now?” → “what do I need to do?” → “when will it ship?” → “is it done?”. Internal jargon (reserve, picking, quotation, sales invoice) is avoided.
- **Cancellation** is not part of the main flow: it is an exception branch with a reason, confirmation, and payment/fulfilment consequences; a separate design is warranted. The happy path is enough for this prototype.
- **Offer confirmation** is not a separate processing stage: the order is still at “Offer ready”, but the confirmation state and the buyer’s next action change. That is why the demo has a `confirmed` scenario on the same `offer` step with a confirmation flag.
- **Payment is separate from processing.** An order has two independent dimensions: the processing stage and the invoice status (`Invoice not issued` → `Unpaid` → `Paid (training)`). This avoids conflating “Offer ready” with “Paid”: an offer can be ready and unpaid, while a partial invoice for 9 matched items already exists during matching. In a real system, a successful payment webhook moves the order to “Handed to fulfilment”; in the prototype the training payment button simulates this.
- In `matching`, the invoice is partial, covering the 9 priced items (the provided `invoice-demo.pdf`, 131 786 ₽). In `offer` and later it is full, covering 10 items (136 366 ₽); a real backend would issue it as a new invoice version while keeping the previous one.

Transitions:

```text
received ──(operator starts matching)──▶ matching
matching ──(all items priced, invoice issued)──▶ offer
offer ──(buyer confirms)──▶ offer + confirmed  [buyer action]
confirmed ──(payment received; training button in demo)──▶ shipment
shipment ──(order shipped)──▶ shipped
```

### Data, totals, and invoices

- The source files `brief.md`, `order.json`, `positions.csv`, and `invoice-demo.pdf` live in the repo root and were **not modified**. The app imports a working copy at `src/data/order.json`; tests verify the source data and totals.
- Money is stored as **integer kopecks** and formatted with `Intl.NumberFormat` for RU/EN. Line total = quantity × unit price; the grand total includes only `matched` items.
- **9 matched items:** `13 178 600` kopecks = **131 786 ₽**. Item No. 10 (`Тройник DN160/110 45°`, 4 pcs) is pending in the source data: it has no price or supplier, is clearly marked as pending, is never shown as “0 ₽”, and is excluded from the total. The UI explains that the total may change once the remaining item is matched.
- **Mock for 10-of-10 states:** to demonstrate a complete offer, the invoice, and later stages, item No. 10 uses an invented supplier “Тройник ПВХ для наружной канализации DN160/110, 45°”, SKU `DEMO-010`, price `1 145 ₽`/pc, ETA `3-5 рабочих дней после оплаты`. Its line total is `4 580 ₽`, and the full total is `13 636 600` kopecks = **136 366 ₽**. These are demo values, not source request data; they appear only in `offer`, `confirmed`, `shipment`, and `shipped`.
- **PDF invoices:**
  - `public/materials/invoice-demo.pdf` — byte-for-byte copy of the provided `invoice-demo.pdf` (9 items, 131 786 ₽), used in `matching`;
  - `public/materials/invoice-demo-10.pdf` — generated 10-item training invoice (unpaid), used in `offer` and `confirmed`;
  - `public/materials/invoice-demo-10-paid.pdf` — the same invoice marked “paid (training)”, used in `shipment` and `shipped`;
  - all three are valid one-page PDFs; download links use a meaningful `download` filename. Regenerate with `npm run generate:invoices` (the script asserts the `13 636 600` kopeck total and leaves the original PDF untouched).
- Buyer/payer details are fictional and marked as training data; the invoice is not intended for actual payment.

### Deploying to a VPS: Docker + nginx + HTTPS

Design: the `gector-sale` container listens on `127.0.0.1:8080` (its nginx serves the built static site with SPA fallback, caching, and security headers), and a reverse proxy provides public HTTPS. Any Linux VPS with Docker Engine and the Docker Compose plugin will do.

1. **DNS:** point an A (and optionally AAAA) record for your domain, e.g. `gector-sale.example.com`, at the server IP and wait for propagation.

2. **Code and container:**

   ```bash
   git clone https://github.com/programistro/gector-sale.git
   cd gector-sale
   docker compose up -d --build

   # verify on the server
   curl -I http://127.0.0.1:8080/
   curl -I http://127.0.0.1:8080/order?state=offer
   curl -I http://127.0.0.1:8080/materials/invoice-demo.pdf
   ```

   Expect `200 OK`, `text/html` for pages, and `application/pdf` for the invoice. If port 8080 is taken, use another one (`APP_PORT=8090 docker compose up -d --build`) and update the proxy config below.

3. **HTTPS proxy — option A, Caddy (simplest; automatic Let’s Encrypt certificate):**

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
   docker compose up -d --build
   docker compose logs -f gector-sale
   docker compose down          # stop
   ```

6. **After deployment**, put the actual HTTPS URL into the “Demo (HTTPS)” block at the top of this README and check the showcase, all six scenarios, and PDF downloads.

The `dist/` build can also be hosted on any static host that supports an SPA fallback to `index.html`, but the steps above reproduce the chosen “own VPS + Docker + nginx” setup.

### Proposed backend architecture

The prototype has no backend; below is a way to turn it into a production service while keeping the same screen model.

**Storage (PostgreSQL):**

- `buyers` / `companies` — buyer and billing details, contacts;
- `orders` — number, buyer, processing stage (`received` / `matching` / `offer` / `shipment` / `shipped`), `version` for optimistic locking, stage timestamps;
- `order_items` — original buyer line, matched supplier product (name, SKU, supplier), quantity, unit, integer-kopeck price and line total, shipping ETA, `pending` / `matched` status;
- `offers` and `offer_items` — frozen offer versions (price and item snapshot), buyer confirmation status;
- `invoices` — number, version, `offer_id`, PDF object key, item count, total, status (`issued`, `paid`, `void`);
- `payments` — payment, provider, external id, amount, status, raw webhook payloads;
- `audit_log` — who/when/what changed, old and new values;
- `users`, `roles` — staff and roles; `outbox` — events for emails/notifications.

**API (REST, e.g. Fastify/NestJS + PostgreSQL):**

| Method and path | Purpose |
| --- | --- |
| `GET /api/orders/:publicId` | buyer-facing order: stage, payment, items, total, available invoices and actions |
| `POST /api/orders/:publicId/offer/confirm` | buyer confirms the offer (idempotent) |
| `POST /api/orders/:publicId/invoices/:invoiceId/checkout` | create a payment-provider checkout link |
| `GET /api/orders/:publicId/invoices/:invoiceId/file` | short-lived signed PDF URL |
| `POST /api/webhooks/payments` | provider webhook: signature check, idempotent payment processing |
| `PATCH /api/staff/orders/:id/items/:itemId` | staff attaches supplier product, price, and ETA |
| `POST /api/staff/orders/:id/offer/publish` | build the offer and invoice, move to `offer` |
| `POST /api/staff/orders/:id/shipments` | hand to fulfilment / mark shipped |

**Access and security:**

- buyers access an order via a one-time magic link / OTP sent to email or phone (or after signing into an account); links expire;
- staff authenticate through corporate SSO with `manager`, `warehouse`, `finance`, `admin` roles; authorization and order ownership are enforced server-side, not just by hiding buttons;
- the public order identifier is a UUID/unpredictable token rather than only a sequential number; rate limiting on auth and downloads;
- invoice PDFs live in private object storage, never in a public directory, and are served only through short-TTL signed URLs;
- all amounts are integer kopecks (`bigint`/integers); VAT and rounding are calculated server-side, and the client only renders them.

**State machine and consistency:**

- stage transitions are enforced server-side by an allowed transition table (e.g. an unpaid order cannot ship, and a confirmed offer cannot be edited without a new version);
- payment is a separate field/entity; the provider webhook moves `confirmed` → `shipment` and marks the invoice paid; duplicate webhooks are safe through idempotency and an event log;
- offer confirmation and payment use `Idempotency-Key`; mutations use optimistic locking on `version`;
- every change goes to `audit_log`, and email/SSE events are queued via an `outbox` (the buyer is notified when the status changes).

**Invoices and payments:**

- invoices are generated server-side from an immutable offer snapshot (a PDF service using pdf-lib/templates), stored in S3-compatible storage (S3/MinIO) with versions; when the offer changes, the old invoice is marked `void` and a new one is issued;
- payments use a hosted checkout from a provider; card data never touches our frontend or server;
- a paid invoice is never overwritten: only its status changes and, if needed, a closing document is generated.

**Frontend:** replace the current `src/domain/scenarios.ts` demo provider with an API client exposing the same view model (stage, payment, items, invoice, action). Updates can use polling or SSE/WebSocket; downloads use signed URLs. The frontend Docker image and nginx config stay as they are.

### Prototype limitations

- No backend, auth, or persistence: the scenario is selected by `?state=`, confirm/pay actions are simulated on the client, and direct links reset the flow. No real money is charged.
- Item No. 10 in 10-of-10 scenarios is a mock; the 136 366 ₽ total differs from the source 131 786 ₽ and belongs only to those demo states.
- Invoices and buyer details are training data, not accounting documents; PDFs are not digitally signed.
- No cancellation/refunds, order editing, manager chat, notifications, change history, or staff cabinet.
- The UI is translated to RU/EN, but product names, buyer details, and PDFs remain Russian per the source data.
- Accessibility received basic checks (semantics, keyboard, focus, contrast, responsiveness); a full WCAG audit and testing across all browsers/screen readers were not performed.
- Modern browsers with `Intl.NumberFormat`, CSS custom properties, and ES modules are required.
- The demo URL at the top of this README is a placeholder until the VPS deployment is done.

### AI usage

An AI assistant (coding agent) was used to prepare this prototype: components and styles, RU/EN copy, the PDF generation script, tests, Docker/nginx configuration, and the draft of this README were produced with its help. The requirements and scope, product decisions (status system, separation of payment and processing, scenarios, mock item No. 10) were discussed and approved by the author; the result was verified by running the app in a browser on desktop and mobile widths, running unit tests, producing the production build, and running the Docker container. The author understands and can explain every decision in the code and this README.

### Fonts and licenses

- **Manrope** — via the `@fontsource-variable/manrope` npm package, SIL Open Font License 1.1.
- **Noto Sans Regular/Bold** — copied from the system `fonts-noto-core` package for PDF generation; SIL OFL 1.1, license text in `scripts/fonts/OFL.txt`, notice in `scripts/fonts/NOTICE.md`. The TTF files are unmodified.
- The **Gector Sale** brand, logo, copy, and design are fictional and created for this test assignment.
