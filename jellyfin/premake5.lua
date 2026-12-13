workspace "JellyfinPlugins"
    configurations {
        "Debug",
        "Release"
    }

    language "C#"
    dotnetframework "net10.0"

    buildoptions {
        "/implicitusings:enable",
        "/nullable:enable"
    }

    nuget {
        "Jellyfin.Controller:12.4.0",
        "Jellyfin.Model:12.4.0"
    }


for _, file in ipairs(os.matchfiles("plugins/*/premake5.lua")) do
    include(path.getdirectory(file))
end