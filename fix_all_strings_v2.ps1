$files = Get-ChildItem "E:\OpenSource\orbit-trust\src\backend\src\Orbit.Trust.Domain\*.cs"
$fixedCount = 0
foreach ($file in $files) {
    $content = Get-Content $file.FullName -Raw
    $originalContent = $content
    
    # Fix string.Empty. -> string.Empty
    $content = $content -replace 'string\.Empty\.', 'string.Empty'
    
    # Fix string literals with trailing period before semicolon or newline
    $content = $content -replace '"PENDING_REVIEW"\.', '"PENDING_REVIEW"'
    $content = $content -replace '"SUCCESS"\.', '"SUCCESS"'
    $content = $content -replace '"PENDING"\.', '"PENDING"'
    $content = $content -replace '"ACTIVE"\.', '"ACTIVE"'
    $content = $content -replace '"open"\.', '"open"'
    $content = $content -replace '"IDENTIFIED"\.', '"IDENTIFIED"'
    $content = $content -replace '"pending_review"\.', '"pending_review"'
    $content = $content -replace '"JSON"\.', '"JSON"'
    $content = $content -replace '"all"\.', '"all"'
    $content = $content -replace '"data_fiduciary"\.', '"data_fiduciary"'
    $content = $content -replace '"data_processor"\.', '"data_processor"'
    $content = $content -replace '"data_principal"\.', '"data_principal"'
    $content = $content -replace '"consent"\.', '"consent"'
    $content = $content -replace '"legitimate-interest"\.', '"legitimate-interest"'
    $content = $content -replace '"legal-obligation"\.', '"legal-obligation"'
    $content = $content -replace '"data_fiduciary"\.', '"data_fiduciary"'
    $content = $content -replace '"data_processor"\.', '"data_processor"'
    $content = $content -replace '"shared_fiduciary"\.', '"shared_fiduciary"'
    $content = $content -replace '"READY"\.', '"READY"'
    $content = $content -replace '"COMPLETED"\.', '"COMPLETED"'
    $content = $content -replace '"REJECTED"\.', '"REJECTED"'
    $content = $content -replace '"CANCELLED"\.', '"CANCELLED"'
    $content = $content -replace '"REQUESTED"\.', '"REQUESTED"'
    $content = $content -replace '"AUTHORIZED"\.', '"AUTHORIZED"'
    $content = $content -replace '"PROCESSING"\.', '"PROCESSING"'
    $content = $content -replace '"IDENTITY_VERIFIED"\.', '"IDENTITY_VERIFIED"'
    $content = $content -replace '"IMPACT_REVIEW_PENDING"\.', '"IMPACT_REVIEW_PENDING"'
    
    # Fix trailing periods on property initializers that should end with semicolon
    # Pattern: = "value". or = true. or = false. followed by whitespace and }
    $content = $content -replace '= "([^"]+)"\.\s*([;\}])', '= "$1"$2'
    $content = $content -replace '= true\.\s*([;\}])', '= true$1'
    $content = $content -replace '= false\.\s*([;\}])', '= false$1'
    $content = $content -replace '= string\.Empty\.\s*([;\}])', '= string.Empty$1'
    
    # Fix missing semicolons on property initializers that end with .
    $content = $content -replace '= "([^"]+)"\.\s*$', '= "$1";' -replace '([^;])\.\s*$', '$1;' -replace '= true\.\s*$', '= true;' -replace '= false\.\s*$', '= false;' -replace '= string\.Empty\.\s*$', '= string.Empty;'
    
    # Fix any remaining trailing periods before semicolon or closing brace
    $content = $content -replace '\.\s*;', ';'
    $content = $content -replace '\.\s*}', '}'
    
    if ($originalContent -ne $content) {
        Set-Content $file.FullName -Value $content
        Write-Host "Fixed: $($file.Name)"
        $fixedCount++
    }
}
Write-Host "Fixed $fixedCount files"