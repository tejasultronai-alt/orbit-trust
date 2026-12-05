$files = Get-ChildItem "E:\OpenSource\orbit-trust\src\backend\src\Orbit.Trust.Domain\*.cs"
$fixedCount = 0
foreach ($file in $files) {
    $content = Get-Content $file.FullName -Raw
    # Fix string.Empty. -> string.Empty
    $newContent = $content -replace 'string\.Empty\.', 'string.Empty'
    # Fix "PENDING_REVIEW". -> "PENDING_REVIEW"
    $newContent = $newContent -replace '"PENDING_REVIEW"\.', '"PENDING_REVIEW"'
    # Fix "SUCCESS". -> "SUCCESS"
    $newContent = $newContent -replace '"SUCCESS"\.', '"SUCCESS"'
    # Fix "PENDING". -> "PENDING"
    $newContent = $newContent -replace '"PENDING"\.', '"PENDING"'
    # Fix "ACTIVE". -> "ACTIVE"
    $newContent = $newContent -replace '"ACTIVE"\.', '"ACTIVE"'
    # Fix "open". -> "open"
    $newContent = $newContent -replace '"open"\.', '"open"'
    # Fix "IDENTIFIED". -> "IDENTIFIED"
    $newContent = $newContent -replace '"IDENTIFIED"\.', '"IDENTIFIED"'
    # Fix "pending_review". -> "pending_review"
    $newContent = $newContent -replace '"pending_review"\.', '"pending_review"'
    # Fix "PENDING". -> "PENDING" (already covered)
    # Fix "JSON". -> "JSON"
    $newContent = $newContent -replace '"JSON"\.', '"JSON"'
    # Fix "all". -> "all"
    $newContent = $newContent -replace '"all"\.', '"all"'
    # Fix "data_fiduciary". -> "data_fiduciary"
    $newContent = $newContent -replace '"data_fiduciary"\.', '"data_fiduciary"'
    
    if ($content -ne $newContent) {
        Set-Content $file.FullName -Value $newContent
        Write-Host "Fixed: $($file.Name)"
        $fixedCount++
    }
}
Write-Host "Fixed $fixedCount files"