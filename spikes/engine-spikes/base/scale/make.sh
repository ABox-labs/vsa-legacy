#!/usr/bin/env bash
set -euo pipefail
projects=$1
types=$2
here=$(cd "$(dirname "$0")" && pwd)
base=$(cd "$here/.." && pwd)
out="$base/../artifacts/scale/p$projects-t$types"
rm -rf "$out"
mkdir -p "$out/Rules" "$out/Storage"
cp -r "$base/sample-app/Notes" "$base/sample-app/lib" "$out/"
find "$out" -type d -name artifacts -prune -exec rm -rf {} +

cat > "$out/Directory.Build.props" <<XML
<Project>
  <PropertyGroup>
    <UseArtifactsOutput>true</UseArtifactsOutput>
    <ArtifactsPath>\$(MSBuildThisFileDirectory)out</ArtifactsPath>
  </PropertyGroup>
</Project>
XML

references=""
for i in $(seq -w 1 "$projects"); do
  mkdir -p "$out/Storage/$i"
  for t in $(seq -w 1 "$types"); do
    sed "s/namespace SampleApp.Storage;/namespace SampleApp.Storage$i;/; s/public class NoteStore(/public class NoteStore$t(/" \
      "$base/sample-app/Storage/NoteStore.cs" > "$out/Storage/$i/NoteStore$t.cs"
  done
  sed "s#../Notes/Notes.csproj#../../Notes/Notes.csproj#; s#../lib/Shared.dll#../../lib/Shared.dll#" "$base/sample-app/Storage/Storage.csproj" > "$out/Storage/$i/Storage$i.csproj"
  references="$references    <ProjectReference Include=\"../Storage/$i/Storage$i.csproj\" />\n"
done

cat > "$out/Rules/Rules.csproj" <<XML
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <TargetFramework>net10.0</TargetFramework>
    <Nullable>enable</Nullable>
    <CopyLocalLockFileAssemblies>true</CopyLocalLockFileAssemblies>
  </PropertyGroup>
  <ItemGroup>
    <ProjectReference Include="../Notes/Notes.csproj" />
$(printf "$references")
    <ProjectReference Include="$base/definition/Definition.csproj" />
    <Reference Include="Shared" HintPath="../lib/Shared.dll" />
  </ItemGroup>
</Project>
XML
cp "$base/rules/Concepts.cs" "$out/Rules/"
cat > "$out/Rules/ScaleArchitecture.cs" <<'CS'
using Newtonsoft.Json;
using SampleApp.Notes;
using SampleApp.Shared.Time;
using Umpire.Spike.Definition;

namespace SampleRules;

public sealed class ScaleArchitecture : Architecture {
    protected override void Rules(RuleBook rules) {
        rules.For<NoteService>().Denies<Note>();
        rules.For<Storage>().Denies<Note>();
        rules.For<Storage>().Denies<Notes>();
        rules.For<Storage>().Denies<Clock>();
        rules.For<Storage>().Denies<SharedTime>();
        rules.For<Storage>().Denies(typeof(JsonConvert));
        rules.For<Storage>().Denies<Json>();
    }
}
CS
echo "$(cd "$out" && pwd)/Rules/Rules.csproj"
