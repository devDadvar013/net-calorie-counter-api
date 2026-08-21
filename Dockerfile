# ─────────────────────────────────────────────────────────────
# مرحله ۱: بیلد (SDK)
# ─────────────────────────────────────────────────────────────
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# کپی فایل پروژه و restore
COPY CalorieCounter.Api.csproj ./
RUN dotnet restore CalorieCounter.Api.csproj

# کپی بقیه فایل‌ها و publish
COPY . ./
RUN dotnet publish CalorieCounter.Api.csproj -c Release -o /app/publish --no-restore

# ─────────────────────────────────────────────────────────────
# مرحله ۲: اجرا (Runtime)
# ─────────────────────────────────────────────────────────────
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app

# استفاده از کاربر non-root (امنیت بهتر)
USER app

# متغیرهای محیطی پیش‌فرض
ENV ASPNETCORE_ENVIRONMENT=Production
ENV DOTNET_SYSTEM_GLOBALIZATION_INVARIANT=false

# کپی خروجی publish شده
COPY --from=build /app/publish ./

EXPOSE 8080

ENTRYPOINT ["dotnet", "CalorieCounter.Api.dll"]
