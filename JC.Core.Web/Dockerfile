# syntax=docker/dockerfile:1

# =========================
# Build stage
# =========================
FROM mcr.microsoft.com/dotnet/sdk:5.0 AS build
WORKDIR /src

# 复制 csproj（利用缓存加速 restore）
COPY ["JC.Core.Web/JC.Core.Web.csproj", "JC.Core.Web/"]
COPY ["JC.Core.Data/JC.Core.Data.csproj", "JC.Core.Data/"]
COPY ["JC.Core.Infrastructure/JC.Core.Infrastructure.csproj", "JC.Core.Infrastructure/"]
COPY ["JC.Core.Interfaces/JC.Core.Interfaces.csproj", "JC.Core.Interfaces/"]
COPY ["JC.Core.Models/JC.Core.Models.csproj", "JC.Core.Models/"]
COPY ["JC.Core.Services/JC.Core.Services.csproj", "JC.Core.Services/"]

RUN dotnet restore "JC.Core.Web/JC.Core.Web.csproj"

# 复制全部源码（配合 .dockerignore 排除 bin/obj）
COPY . .

WORKDIR /src/JC.Core.Web

# 发布（Release）
RUN dotnet publish "JC.Core.Web.csproj" -c Release -o /app/publish

# =========================
# Runtime stage (FINAL)
# =========================
FROM mcr.microsoft.com/dotnet/aspnet:5.0 AS final
WORKDIR /app

# ---- 基础环境变量（建议显式）----
ENV TZ=Asia/Shanghai \
    ASPNETCORE_URLS=http://0.0.0.0:8080 \
    DOTNET_SYSTEM_GLOBALIZATION_INVARIANT=false \
    # 启用 System.Drawing 的 Unix 支持
    SystemDrawing_EnableUnixSupport=1

EXPOSE 8080

# ---- 更新 apt 源为 archive 仓库（解决 buster 过期问题）----
# 备份原文件
RUN cp /etc/apt/sources.list /etc/apt/sources.list.bak

# 替换为 archive 仓库
RUN sed -i 's/deb.debian.org/archive.debian.org/g' /etc/apt/sources.list \
    && sed -i 's|security.debian.org/debian-security|archive.debian.org/debian-security|g' /etc/apt/sources.list \
    && sed -i '/buster-updates/d' /etc/apt/sources.list \
    && echo "deb http://archive.debian.org/debian buster main contrib non-free" > /etc/apt/sources.list \
    && echo "deb http://archive.debian.org/debian-security buster/updates main contrib non-free" >> /etc/apt/sources.list

# ---- 安装运行时依赖：libgdiplus + 字体/渲染/时区 ----
RUN apt-get update \
    && apt-get install -y --no-install-recommends \
        # libgdiplus 相关（先安装必要的基础包）
        libgdiplus \
        libc6-dev \
        libx11-6 \
        libx11-dev \
        # 图形库依赖
        libcairo2 \
        libpango1.0-0 \
        libpango1.0-dev \
        # 图片格式支持
        libjpeg62-turbo \
        libjpeg62-turbo-dev \
        libgif7 \
        libtiff5 \
        # 字体相关
        libfontconfig1 \
        fontconfig \
        # 基础字体
        fonts-dejavu-core \
        fonts-dejavu-extra \
        fonts-liberation \
        fonts-liberation2 \
        # 其他
        ca-certificates \
        tzdata \
    && rm -rf /var/lib/apt/lists/* \
    && apt-get clean

# ---- 创建 libgdiplus 符号链接（多路径兼容）----
# 查找 libgdiplus.so 的准确位置
RUN ldconfig -p | grep gdiplus || true \
    && find /usr -name "libgdiplus.so*" 2>/dev/null || true

# 创建符号链接
RUN if [ -f /usr/lib/libgdiplus.so ]; then \
        ln -sf /usr/lib/libgdiplus.so /usr/lib/gdiplus.dll && echo "Created link from /usr/lib/libgdiplus.so"; \
    elif [ -f /usr/lib/x86_64-linux-gnu/libgdiplus.so ]; then \
        ln -sf /usr/lib/x86_64-linux-gnu/libgdiplus.so /usr/lib/gdiplus.dll && echo "Created link from /usr/lib/x86_64-linux-gnu/libgdiplus.so"; \
    else \
        echo "Warning: libgdiplus.so not found in expected locations" && find /usr -name "libgdiplus.so*" 2>/dev/null; \
    fi

# ---- 更新字体缓存 ----
RUN fc-cache -f -v

# ---- 创建非 root 用户（更符合生产）----
#RUN useradd -m -u 10001 appuser

# ---- 创建运行时目录结构 ----
# 你 compose 里会挂载：
#   /app/App_Data
#   /app/wwwroot/UploadFile
#   /app/fonts/simhei.ttf
#   /app/logs
#RUN mkdir -p /app/App_Data /app/wwwroot/UploadFile /app/fonts /app/logs \
    #&& chown -R appuser:appuser /app

# 关键：一定要带尾部 / 和 ./
COPY --from=build /app/publish/ ./

# 如果你的发布产物里包含 wwwroot 等静态文件，这里一并确保权限
#RUN chown -R appuser:appuser /app

#USER appuser

# （可选）健康检查：需要镜像内有 curl 或 wget。
# 由于上面没装 curl，为了保持镜像瘦身，这里默认不启用。
# 如需启用，可额外安装 curl 并打开以下 HEALTHCHECK。
# HEALTHCHECK --interval=30s --timeout=5s --start-period=30s --retries=3 \
#   CMD curl -fsS http://127.0.0.1:8080/health || exit 1

ENTRYPOINT ["dotnet", "JC.Core.Web.dll"]