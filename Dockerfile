FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY PersonalResearchAssistantV5.csproj ./
RUN dotnet restore PersonalResearchAssistantV5.csproj
COPY . .
RUN dotnet publish PersonalResearchAssistantV5.csproj -c Release -o /app/publish --no-restore /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
RUN addgroup --system research && adduser --system --ingroup research research \
    && mkdir -p /app/App_Data/uploads \
    && chown -R research:research /app
COPY --from=build --chown=research:research /app/publish .
COPY --from=build --chown=research:research /src/docs/index.html /src/docs/app.js /src/docs/styles.css /src/docs/favicon.svg ./docs/
USER research
EXPOSE 8080
ENTRYPOINT ["dotnet", "PersonalResearchAssistantV5.dll"]
