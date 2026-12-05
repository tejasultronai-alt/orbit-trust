$files = Get-ChildItem "E:\OpenSource\orbit-trust\src\backend\src\Orbit.Trust.Domain\*.cs"
$fixedCount = 0
foreach ($file in $files) {
    $content = Get-Content $file.FullName -Raw
    $newContent = $content -replace 'string\.Empty\.', 'string.Empty'
    if ($content -ne $newContent) {
        Set-Content $file.FullName -Value $newContent
        Write-Host "Fixed: $($file.Name)"
        $fixedCount++
    }
}
Write-Host "Fixed $fixedCount files"