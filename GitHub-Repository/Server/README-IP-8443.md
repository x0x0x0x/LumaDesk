# HTTPS по IP на порту 8443

Этот вариант подходит, если порт 443 занят другим сервисом, а TCP 80 и 8443 свободны и доступны извне. Установите Docker Engine с плагином Compose. Проверьте его командой `docker compose version`.

Из папки `Server` создайте `.env.ip` на основе `.env.ip.example` (если файла ещё нет) и впишите публичный IPv4 в `SERVER_IP`. Примерный IP из шаблона нужно заменить своим.

```bash
test -f .env.ip || cp .env.ip.example .env.ip
nano .env.ip
docker compose -p lumadesk --env-file .env.ip -f compose.ip-8443.yaml config --quiet &&
docker compose -p lumadesk --env-file .env.ip -f compose.ip-8443.yaml up -d --build
docker compose -p lumadesk --env-file .env.ip -f compose.ip-8443.yaml logs --tail=60 caddy api
```

Откройте на компьютере `https://ВАШ_IP:8443/health` и дождитесь ответа со статусом `ok`. В клиенте укажите `https://ВАШ_IP:8443`. Оставьте TCP 80 доступным для продления сертификата.

Если сервер уже работает в Docker, сначала сделайте резервную копию базы. Используйте прежнее имя проекта Compose, чтобы сохранить привязку к тому базы. Пример выше использует имя `lumadesk`. Конфигурации на 443 и 8443 — два варианта запуска одного сервера.
