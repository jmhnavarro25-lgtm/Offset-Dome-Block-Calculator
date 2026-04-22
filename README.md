# Offset Dome Block — Volume Calculator

A small ASP.NET Core (.NET 10) web app that calculates the volume of a unique
irregular solid called an **Offset Dome Block**. The frontend is plain HTML/CSS/JS;
the backend is a single minimal-API endpoint written in C#.

## The shape

The Offset Dome Block is composed of three parts:

1. A rectangular base block of length `L`, width `W` and height `H`.
2. A half-ellipsoid dome on top with semi-axes `a`, `b`, `c`. The dome may be
   smaller than the base (it is "offset"), but its volume is `(2/3)·π·a·b·c`
   regardless of position.
3. A vertical cylindrical bore of radius `r` drilled through the entire block.

**Volume formula**

```
V = (L · W · H) + (2/3) · π · a · b · c − (π · r² · H)
```

## Project layout

```
RoofBlockCalculator/
├── Program.cs                   # ASP.NET Core minimal-API host + JSON endpoint
├── VolumeCalculator.cs          # Pure C# class with input validation + formula
├── RoofBlockCalculator.csproj   # .NET 10 web SDK project file
├── Dockerfile                   # Multi-stage build for Render / any container host
├── README.md                    # This file
└── wwwroot/
    └── index.html               # Modern blue UI (single page)
```

## Run locally

Requirements: .NET 10 SDK installed.

```bash
dotnet restore
dotnet run
```

The site is served at `http://localhost:5000` (or the URL printed in the console).

## Deploy to Render

1. Push this folder to GitHub.
2. In Render, create a **new Web Service** and choose **Docker** as the runtime.
3. Point Render at the repository — it will detect the `Dockerfile` automatically.
4. Render injects a `PORT` environment variable, which `Program.cs` reads on startup.

No additional environment variables are required.

## API

`POST /api/calculate`

```json
{
  "length": 2,
  "width": 1.5,
  "height": 0.8,
  "domeSemiAxisA": 0.9,
  "domeSemiAxisB": 0.6,
  "domeSemiAxisC": 0.4,
  "boreRadius": 0.15
}
```

Response:

```json
{
  "blockVolume": 2.4,
  "domeVolume": 0.4524,
  "boreVolume": 0.0565,
  "totalVolume": 2.7959
}
```
