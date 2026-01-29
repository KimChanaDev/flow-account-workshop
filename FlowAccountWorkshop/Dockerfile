FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /app
COPY FlowAccountWorkshop.csproj ./
RUN dotnet restore
COPY . ./
RUN dotnet publish -c Release -o out

FROM mcr.microsoft.com/dotnet/aspnet:10.0
ARG APP_ENV="Development"
ENV ASPNETCORE_ENVIRONMENT $APP_ENV
WORKDIR /app
COPY --from=build /app/out ./
EXPOSE 8080
ENTRYPOINT ["dotnet", "FlowAccountWorkshop.dll"]