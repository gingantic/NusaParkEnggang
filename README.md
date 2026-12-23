# NusaParkEnggang

## Requirements

### Software
- **.NET 10 SDK** — project targets `net10.0`
- **Microsoft SQL Server 2022** — local database server (`NusaParkDb`, Windows authentication)

### Hardware (minimum)
- **OS**: Windows 10/11, Linux, or macOS
- **RAM**: 4 GB
- **Disk space**: ~500 MB (SDK + NuGet cache + build)

### Network
- Available local ports:
  - `http://localhost:5100` (HTTP)
  - `https://localhost:7152` (HTTPS, development)
- Internet connection on first NuGet package restore (if not cached)

## Running
```bash
dotnet run
```
Then open `http://localhost:5100` in your browser.
