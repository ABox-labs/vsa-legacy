#!/usr/bin/env bash
set -euo pipefail
projects=$1
here=$(cd "$(dirname "$0")" && pwd)
spike=$(cd "$here/../.." && pwd)
out="$spike/artifacts/scale/p$projects"
rm -rf "$out"
mkdir -p "$out/Storage"
cp -r "$spike/app/Notes" "$out/"
printf 'umpire.architecture = "Sample.Pack.SamplePack, Sample.Pack"\n' > "$out/.umpireconfig"
sed -i "s#</Project>#  <ItemGroup>\n    <ProjectReference Include=\"$spike/engine/packs/sample-pack/Pack.csproj\" />\n  </ItemGroup>\n</Project>#" "$out/Notes/Notes.csproj"

cat > "$out/Directory.Build.props" <<XML
<Project>
  <PropertyGroup>
    <UseArtifactsOutput>true</UseArtifactsOutput>
    <ArtifactsPath>\$(MSBuildThisFileDirectory)out</ArtifactsPath>
  </PropertyGroup>
</Project>
XML

for i in $(seq -w 1 "$projects"); do
  mkdir -p "$out/Storage/$i"
  sed "s/namespace SampleApp.Storage;/namespace SampleApp.Storage$i;/" "$spike/app/Storage/NoteStore.cs" > "$out/Storage/$i/NoteStore.cs"
  sed "s#../Notes/Notes.csproj#../../Notes/Notes.csproj#; s#../../externals/Shared.dll#$spike/externals/Shared.dll#" "$spike/app/Storage/Storage.csproj" > "$out/Storage/$i/Storage$i.csproj"
done
echo "$out"
