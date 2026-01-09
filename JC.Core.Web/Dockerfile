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

ENV TZ=Asia/Shanghai
ENV ASPNETCORE_URLS=http://0.0.0.0:8080
EXPOSE 8080

# 运行时目录（文件上传/日志等）
RUN mkdir -p /app/App_Data /app/wwwroot/UploadFile /app/fonts

# 关键：一定要带尾部 / 和 ./
COPY --from=build /app/publish/ ./

ENTRYPOINT ["dotnet", "JC.Core.Web.dll"]
