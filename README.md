# Simple AI Translator

极简网页版 AI 翻译工具。

- 后端：.NET 8 Minimal API
- 前端：静态 `wwwroot/index.html` + Vanilla JavaScript + Tailwind CDN
- 部署：Docker / Docker Compose

## 本地运行

```powershell
dotnet run
```

默认访问：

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

如果服务器尚未安装，请先安装 Docker 与 Compose 插件。

### 2. 上传项目

将项目放到服务器，例如：

```bash
/opt/simple-ai-translator
```

### 3. 启动服务

```bash
cd /opt/simple-ai-translator
docker compose up -d --build
```

### 4. 放行端口

如果直接暴露应用，可放行 `8080` 端口。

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

如果域名已解析到服务器，可配合 Certbot 为 Nginx 签发证书。

## 说明

- 浏览器访问的是同一个 .NET 服务提供的静态页面与 API，因此默认没有浏览器侧跨域问题。
- 后端负责请求 Pollinations 接口，避免前端直接访问上游模型服务。
