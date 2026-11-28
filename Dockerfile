FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY PersonalResearchAssistantV5.csproj ./
RUN dotnet restore PersonalResearchAssistantV5.csproj
COPY . .
RUN dotnet publish PersonalResearchAssistantV5.csproj -c Release -o /app/publish --no-restore /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
RUN mkdir -p /app/App_Data/uploads && chown "$APP_UID" /app/App_Data/uploads
COPY --from=build /app/publish .
COPY --from=build /src/docs/index.html /src/docs/app.js /src/docs/styles.css /src/docs/favicon.svg ./docs/
USER $APP_UID
EXPOSE 8080
ENTRYPOINT ["dotnet", "PersonalResearchAssistantV5.dll"]
