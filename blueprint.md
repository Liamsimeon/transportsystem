# FleetFlow Application Blueprint

## Overview

FleetFlow is a fleet management application designed to track deliveries, vehicles, and drivers. The backend is built with ASP.NET Core Web API, and the frontend will feature an interactive map to visualize delivery locations.

## Project Structure

- **FleetFlow.Api**: The main ASP.NET Core Web API project.
- **FleetFlow.Core**: Contains core business logic and interfaces.
- **FleetFlow.Data**: Manages data access using Entity Framework Core.
- **wwwroot**: Contains static frontend assets (HTML, CSS, JS).

## Current Plan: Implement Leaflet.js Map

### 1. Enable Static Files

- Configure the ASP.NET Core application to serve static files from the `wwwroot` directory by adding `app.UseStaticFiles()` to `Program.cs`.

### 2. Create `index.html`

- Create a new `wwwroot` directory if it doesn't exist.
- Add an `index.html` file inside `wwwroot` to serve as the main page.

### 3. Integrate Leaflet.js

- Link to the Leaflet CSS and JavaScript files from a CDN in `index.html`.
- Add a `<div>` element to `index.html` that will act as the map container.
- Write JavaScript to initialize the map, add a tile layer from OpenStreetMap, and place a marker on a sample location.

### 4. Set as Default Page

- Modify `Program.cs` to redirect the root URL (`/`) to `/index.html`.
