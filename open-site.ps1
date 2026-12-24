$url = 'http://localhost:5070'
for ($i = 0; $i -lt 60; $i++) {
    try {
        $response = Invoke-WebRequest -Uri $url -UseBasicParsing -TimeoutSec 1
        if ($response.StatusCode -lt 500) {
            Start-Process $url
            exit 0
        }
    } catch {
    }
    Start-Sleep -Milliseconds 500
}
