# Simple AI Translator

A minimal web-based AI translator.

- Backend: .NET 8 Minimal API
- Frontend: static `wwwroot/index.html` + Vanilla JavaScript + Tailwind CDN
- Deployment: Docker / Docker Compose

## Run Locally

```powershell
dotnet run
```

Default URL:

```text
http://localhost:5000
```

## Docker

### Build Image

```powershell
docker build -t simple-ai-translator .
```

### Run Container

```powershell
docker run -d --name simple-ai-translator -p 8080:8080 simple-ai-translator
```

Open:

```text
http://localhost:8080
```

## Docker Compose

### Start

```powershell
docker compose up -d --build
```

### Stop

```powershell
docker compose down
```

### Logs

```powershell
docker compose logs -f
```

## Linux Server Deployment

The example below assumes Ubuntu + Docker.

### 1. Install Docker / Compose

Install Docker Engine and the Docker Compose plugin if they are not already available on the server.

### 2. Upload the Project

Upload the project to a server directory, for example:

```bash
/opt/simple-ai-translator
```

### 3. Start the Service

```bash
cd /opt/simple-ai-translator
docker compose up -d --build
```

### 4. Open the Port

If you expose the app directly, allow port `8080` in your firewall / security group.

### 5. Recommended: Use Nginx as a Reverse Proxy

Example Nginx config:

```nginx
server {
    listen 80;
    server_name your-domain.com;

    location / {
        proxy_pass http://127.0.0.1:8080;
        proxy_http_version 1.1;
        proxy_set_header Host $host;
        proxy_set_header X-Real-IP $remote_addr;
        proxy_set_header X-Forwarded-For $proxy_add_x_forwarded_for;
        proxy_set_header X-Forwarded-Proto $scheme;
    }
}
```

Reload Nginx:

```bash
sudo nginx -t
sudo systemctl reload nginx
```

## HTTPS

If your domain already points to the server, you can use Certbot to issue an HTTPS certificate for Nginx.

## Notes

- The browser loads both the static page and the API from the same .NET service, so there is no browser-side cross-origin issue in the default deployment.
- The backend calls the Pollinations API so the frontend does not need to access the upstream model endpoint directly.

---

<details>
<summary>中文说明（点击展开）</summary>

## 简介

这是一个极简网页版 AI 翻译工具。

- 后端：.NET 8 Minimal API
- 前端：静态 `wwwroot/index.html` + Vanilla JavaScript + Tailwind CDN
- 部署：Docker / Docker Compose

## 本地运行

```powershell
dotnet run
```

默认访问地址：

```text
http://localhost:5000
```

## Docker

### 构建镜像

```powershell
docker build -t simple-ai-translator .
```

### 运行容器

```powershell
docker run -d --name simple-ai-translator -p 8080:8080 simple-ai-translator
```

访问：

```text
http://localhost:8080
```

## Docker Compose

### 启动

```powershell
docker compose up -d --build
```

### 停止

```powershell
docker compose down
```

### 查看日志

```powershell
docker compose logs -f
```

## Linux 服务器部署

以下示例适用于 Ubuntu + Docker。

### 1. 安装 Docker / Compose

如果服务器尚未安装，请先安装 Docker Engine 与 Docker Compose 插件。

### 2. 上传项目

将项目上传到服务器目录，例如：

```bash
/opt/simple-ai-translator
```

### 3. 启动服务

```bash
cd /opt/simple-ai-translator
docker compose up -d --build
```

### 4. 放行端口

如果直接暴露应用，请在防火墙或安全组中放行 `8080` 端口。

### 5. 推荐：使用 Nginx 反向代理

Nginx 示例配置：

```nginx
server {
    listen 80;
    server_name your-domain.com;

    location / {
        proxy_pass http://127.0.0.1:8080;
        proxy_http_version 1.1;
        proxy_set_header Host $host;
        proxy_set_header X-Real-IP $remote_addr;
        proxy_set_header X-Forwarded-For $proxy_add_x_forwarded_for;
        proxy_set_header X-Forwarded-Proto $scheme;
    }
}
```

重载 Nginx：

```bash
sudo nginx -t
sudo systemctl reload nginx
```

## HTTPS

如果域名已经解析到服务器，可使用 Certbot 为 Nginx 签发 HTTPS 证书。

## 说明

- 浏览器访问的静态页面和 API 都来自同一个 .NET 服务，因此默认部署下没有浏览器侧跨域问题。
- 后端负责请求 Pollinations 接口，前端无需直接访问上游模型接口。

</details>
