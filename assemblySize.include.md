### Assembly Sizes

|                | Empty Assembly | With Polyfill | Diff      | Ensure    | ArgumentExceptions | StringInterpolation | Nullability |
|----------------|----------------|---------------|-----------|-----------|--------------------|---------------------|-------------|
| netstandard2.0 |          8.0KB |       435.0KB |  +427.0KB |    +8.5KB |             +6.0KB |              +9.0KB |     +14.0KB |
| netstandard2.1 |          8.5KB |       377.0KB |  +368.5KB |    +9.0KB |             +6.5KB |              +9.0KB |     +13.5KB |
| net461         |          8.5KB |       433.0KB |  +424.5KB |    +9.0KB |             +6.5KB |              +9.0KB |     +14.0KB |
| net462         |          7.0KB |       436.5KB |  +429.5KB |    +9.0KB |             +6.5KB |              +9.0KB |     +14.0KB |
| net47          |          7.0KB |       436.5KB |  +429.5KB |    +9.0KB |             +6.5KB |              +9.0KB |     +14.0KB |
| net471         |          8.5KB |       436.5KB |  +428.0KB |    +9.0KB |             +6.5KB |              +9.0KB |     +14.0KB |
| net472         |          8.5KB |       434.0KB |  +425.5KB |    +9.0KB |             +6.5KB |              +9.5KB |     +14.5KB |
| net48          |          8.5KB |       434.0KB |  +425.5KB |    +9.0KB |             +6.5KB |              +9.5KB |     +14.5KB |
| net481         |          8.5KB |       434.0KB |  +425.5KB |    +9.0KB |             +6.5KB |              +9.5KB |     +14.5KB |
| netcoreapp2.0  |          9.0KB |       411.0KB |  +402.0KB |    +9.0KB |             +6.5KB |              +9.0KB |     +14.0KB |
| netcoreapp2.1  |          9.0KB |       386.0KB |  +377.0KB |    +8.5KB |             +6.5KB |              +9.0KB |     +14.0KB |
| netcoreapp2.2  |          9.0KB |       386.0KB |  +377.0KB |    +8.5KB |             +6.5KB |              +9.0KB |     +14.0KB |
| netcoreapp3.0  |          9.5KB |       378.5KB |  +369.0KB |    +8.5KB |             +6.0KB |              +9.0KB |     +13.5KB |
| netcoreapp3.1  |          9.5KB |       378.5KB |  +369.0KB |    +8.5KB |             +6.0KB |              +9.0KB |     +13.5KB |
| net5.0         |          9.5KB |       342.0KB |  +332.5KB |    +9.0KB |             +6.5KB |              +9.5KB |     +14.0KB |
| net6.0         |         10.0KB |       279.5KB |  +269.5KB |    +9.5KB |             +7.0KB |              +1.0KB |      +3.5KB |
| net7.0         |         10.0KB |       256.0KB |  +246.0KB |    +9.0KB |             +5.5KB |           +512bytes |      +3.0KB |
| net8.0         |          9.5KB |       237.5KB |  +228.0KB |    +8.5KB |                    |           +512bytes |      +3.0KB |
| net9.0         |         10.0KB |       158.5KB |  +148.5KB |    +8.5KB |                    |           +512bytes |      +3.5KB |
| net10.0        |         10.0KB |       132.5KB |  +122.5KB |    +8.0KB |                    |           +512bytes |      +3.0KB |
| net11.0        |         10.0KB |        19.0KB |    +9.0KB |    +9.0KB |                    |           +512bytes |      +4.0KB |


### Assembly Sizes with EmbedUntrackedSources

|                | Empty Assembly | With Polyfill | Diff      | Ensure    | ArgumentExceptions | StringInterpolation | Nullability |
|----------------|----------------|---------------|-----------|-----------|--------------------|---------------------|-------------|
| netstandard2.0 |          8.0KB |       635.2KB |  +627.2KB |   +16.1KB |             +7.7KB |             +13.9KB |     +19.4KB |
| netstandard2.1 |          8.5KB |       543.6KB |  +535.1KB |   +16.6KB |             +8.2KB |             +13.9KB |     +18.9KB |
| net461         |          8.5KB |       633.9KB |  +625.4KB |   +16.6KB |             +8.2KB |             +13.9KB |     +19.4KB |
| net462         |          7.0KB |       637.4KB |  +630.4KB |   +16.6KB |             +8.2KB |             +13.9KB |     +19.4KB |
| net47          |          7.0KB |       637.4KB |  +630.4KB |   +16.6KB |             +8.2KB |             +13.9KB |     +19.4KB |
| net471         |          8.5KB |       637.5KB |  +629.0KB |   +16.6KB |             +8.2KB |             +13.9KB |     +19.4KB |
| net472         |          8.5KB |       633.6KB |  +625.1KB |   +16.6KB |             +8.2KB |             +14.4KB |     +19.9KB |
| net48          |          8.5KB |       633.6KB |  +625.1KB |   +16.6KB |             +8.2KB |             +14.4KB |     +19.9KB |
| net481         |          8.5KB |       633.6KB |  +625.1KB |   +16.6KB |             +8.2KB |             +14.4KB |     +19.9KB |
| netcoreapp2.0  |          9.0KB |       599.9KB |  +590.9KB |   +16.6KB |             +8.2KB |             +13.9KB |     +19.4KB |
| netcoreapp2.1  |          9.0KB |       559.7KB |  +550.7KB |   +16.1KB |             +8.2KB |             +13.9KB |     +19.4KB |
| netcoreapp2.2  |          9.0KB |       559.7KB |  +550.7KB |   +16.1KB |             +8.2KB |             +13.9KB |     +19.4KB |
| netcoreapp3.0  |          9.5KB |       543.8KB |  +534.3KB |   +16.1KB |             +7.7KB |             +13.9KB |     +18.9KB |
| netcoreapp3.1  |          9.5KB |       543.8KB |  +534.3KB |   +16.1KB |             +7.7KB |             +13.9KB |     +18.9KB |
| net5.0         |          9.5KB |       489.3KB |  +479.8KB |   +16.6KB |             +8.2KB |             +14.4KB |     +19.4KB |
| net6.0         |         10.0KB |       404.9KB |  +394.9KB |   +17.1KB |             +8.7KB |              +1.6KB |      +4.2KB |
| net7.0         |         10.0KB |       367.3KB |  +357.3KB |   +16.5KB |             +6.9KB |              +1.1KB |      +3.7KB |
| net8.0         |          9.5KB |       336.6KB |  +327.1KB |   +15.9KB |          +299bytes |              +1.1KB |      +3.7KB |
| net9.0         |         10.0KB |       228.8KB |  +218.8KB |   +15.9KB |                    |              +1.1KB |      +4.2KB |
| net10.0        |         10.0KB |       191.9KB |  +181.9KB |   +15.4KB |                    |              +1.1KB |      +3.7KB |
| net11.0        |         10.0KB |        28.0KB |   +18.0KB |   +16.4KB |                    |              +1.1KB |      +4.7KB |
