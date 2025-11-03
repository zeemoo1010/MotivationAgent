# MotivationAgent

Small ASP.NET Core Web API that returns short motivational replies based on an incoming `TelexMessage`. Targets .NET 9.

## Project flow

1. Client POSTs JSON to `POST /Motivation`.
2. ASP.NET Core model binder deserializes body to `TelexMessage` (`Entity/TelexMessage.cs`).
3. `MotivationController` injects `MotivationService` (registered in `Program.cs`) and calls `GenerateResponse`.
4. `MotivationService` (`Service/MotivationService.cs`) performs simple keyword matching (`tired`, `sad`, `happy`, `angry`) and returns a short reply.
5. Controller returns JSON: `{ "reply": "..." }`. Swagger is enabled in Development for interactive testing.

## Key files

- `MotivationAgent.csproj` — targets `net9.0` and references Swashbuckle (Swagger).
- `Program.cs` — app bootstrap: adds controllers, Swagger, registers `MotivationService` as a singleton, maps controllers.
- `Controllers/MotivationController.cs` — exposes `POST /Motivation`.
- `Service/MotivationService.cs` — business logic that generates replies.
- `Entity/TelexMessage.cs` — DTO (`User`, `Message`).
- `Dockerfile` — multi-stage Docker build (build → publish → final image).
- `.dockerignore` — reduces image build context (open in workspace).

## Dockerfile (what changed / included)

The project includes a multi-stage Dockerfile that:
- Uses the .NET 9 SDK image for the build stage.
- Restores, builds, and publishes the app with `/p:UseAppHost=false`.
- Copies published output into a final image and runs `dotnet MotivationAgent.dll`.

Note: The current Dockerfile references `FROM base AS final` but the `base` stage is not defined in the file. To produce a runnable final image, add a base stage or change the final stage to use the ASP.NET runtime image. Example fix (apply to the Dockerfile):


or change the final stage to:

The rest of the Dockerfile behavior:
- Build stage uses `ARG BUILD_CONFIGURATION=Release`.
- Publish stage runs `dotnet publish ... -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false`.
- Final image sets `WORKDIR /app`, copies published output and `ENTRYPOINT ["dotnet", "MotivationAgent.dll"]`.

## How to run locally

Using `dotnet` CLI:
Open the printed HTTPS URL (Swagger UI is available when running in Development).

Using Visual Studio 2022:
- Open solution and use __Debug > Start Debugging__ or __Debug > Start Without Debugging__.

## How to build and run Docker image

Build:


Run (map ports and enable HTTP only inside container):


Enable Swagger UI inside the container (Development environment):


Then browse to `http://localhost:5000/swagger` (if Swagger enabled).

## Example request

POST /Motivation


Response


## Notes & quick extension ideas

- Matching is simple substring checks in `MotivationService`. Consider sentiment analysis or an NLP library for nuance.
- `MotivationService` is registered as a singleton — if you add state, change lifetime appropriately.
- Add unit tests around `MotivationService.GenerateResponse`.
- If you want the Dockerfile fixed automatically, I can generate the corrected Dockerfile for you.
