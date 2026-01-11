# SQLite Fallback Feature

## Overview

RaiderRed now includes automatic SQLite fallback storage when the API server or SQL server is unavailable. This ensures scan results are always saved locally even when the backend is down.

## How It Works

### Automatic Detection

- On first operation, RaiderRed checks if the API server is available
- If the API is unreachable, it automatically switches to SQLite storage
- A warning message notifies you when using SQLite fallback mode

### Storage Locations

- **API Mode**: Data is sent to the configured API endpoint (default: <http://raiderredapi.test>)
- **SQLite Mode**: Data is stored in a local `raiderred.db` file in the application directory

### Features

- ✅ Automatic fallback - no configuration needed
- ✅ Same data structure - seamless transition between storage modes
- ✅ Full scan history preserved locally
- ✅ View subdomain trees from local database
- ✅ Manual connection testing in Settings

## Using the Feature

### Normal Operation

Simply run scans as usual. RaiderRed will automatically:

1. Check API availability
2. Save to API if available, or SQLite if not
3. Display appropriate success/warning messages

### Settings Configuration

Navigate to Settings → API Configuration to:

- View current storage mode (API or SQLite)
- Test API connection manually
- Change API URL
- Reset connection check to retest availability

### Viewing Saved Data

All saved scans (whether from API or SQLite) appear in:

- 📜 History menu
- 📊 View Subdomain Tree

The tool automatically retrieves data from the appropriate source.

## Technical Details

### Database Schema

SQLite database includes two tables:

- **Targets**: Stores target names and timestamps
- **Subdomains**: Stores subdomain discovery data including IPs, CNAMEs, and identified technologies

### File Location

- Database file: `raiderred.db` (created in application directory)
- Automatically created on first use
- No manual setup required

### Connection Testing

- Tests API on first operation each session
- Cached result for performance
- Can be reset via Settings menu
- Automatic retry on next session

## Example Workflow

```
1. Start RaiderRed
2. Select External Scan
3. Enter target domain
4. RaiderRed checks API...
   - ✅ API available → saves to API
   - ⚠️ API unavailable → saves to SQLite (with warning)
5. View results in History or Subdomain Tree
```

## Benefits

### Reliability

- Never lose scan data due to network issues
- Continue working offline or with API down
- Automatic recovery when API becomes available

### Simplicity

- Zero configuration required
- Transparent operation
- Same user experience regardless of storage mode

### Flexibility

- Easy transition between API and local storage
- Manual override available in Settings
- Support for hybrid scenarios

## Troubleshooting

### "API unavailable" warning appears

- **Normal**: API server is down or unreachable
- **Action**: Scans will save to SQLite automatically
- **Resolution**: Check API server or update URL in Settings

### Can't find saved scans

- Check both History and View Subdomain Tree menus
- Verify `raiderred.db` file exists in application directory
- Try "Reset Connection Check" in Settings

### Switch from SQLite back to API

- Ensure API server is running
- Go to Settings → API Configuration
- Select "Reset Connection Check"
- Run next scan - will automatically detect API

## Migration Notes

### Existing Data

- Previous API-saved data remains accessible when API is available
- SQLite data is separate but uses same data model
- No automatic sync between API and SQLite storage

### Future Enhancements

Potential improvements:

- [ ] Sync local SQLite data to API when connection restored
- [ ] Export/import between storage modes
- [ ] Configurable storage preference
- [ ] Dual storage (save to both API and SQLite)
