# Oliver Institute of Technology (MVC)

ISTE 340 Project 3 combines RIT's public iSchool data with ASP.NET Core MVC, Razor, jQuery UI and DataTables. The original assignment includes a course catalog, degree search, a faculty and staff directory, minor course dialogs, and employment tables.

[Browse the GitHub Pages demo](https://ogxluxuries.github.io/oit-mvc/). It contains Razor pages rendered from the live RIT API at build time. The interactive controls run in the browser.

## Run locally

Install the .NET 8 SDK, then run:

```sh
dotnet run --project OIT
```

Open the local address reported in the console. The MVC app reads the RIT API at request time.

## Build the static demo

Install Python 3 and run:

```sh
python scripts/export_pages.py --base-path /oit-mvc --output _site
```

The script publishes the MVC app, renders its pages, and writes the static demo. Publish the contents of the output directory to the Pages source branch.
