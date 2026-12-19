param([string]$ProjectRoot = (Split-Path $PSScriptRoot -Parent))
$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.Speech
$resources = Join-Path $ProjectRoot 'Invisible Wars/Assets/Content/Resources'
$synth = New-Object System.Speech.Synthesis.SpeechSynthesizer
$format = New-Object System.Speech.AudioFormat.SpeechAudioFormatInfo(24000, [System.Speech.AudioFormat.AudioBitsPerSample]::Sixteen, [System.Speech.AudioFormat.AudioChannel]::Mono)
$sets = @(@{Story='WhenTheShepherdMustLeave';Folder='MinisterVoice'}, @{Story='TheOneHeCameLookingFor';Folder='ProdigalVoice'})
try {
 foreach ($set in $sets) {
  $pages = (Get-Content -Raw -Encoding UTF8 (Join-Path $resources ('Story/'+$set.Story+'.json')) | ConvertFrom-Json).epilogue
  $folder = Join-Path $resources ('PrototypeAudio/'+$set.Folder)
  $manifest = @()
  for ($i=0; $i -lt $pages.Count; $i++) {
   $page = $pages[$i]
   $female = $page.speaker.StartsWith('Mother') -or $page.speaker -eq 'Little girl'
   $voice = if ($female) {'Microsoft Zira Desktop'} else {'Microsoft David Desktop'}
   $synth.SelectVoice($voice)
   $synth.Rate = if ($page.speaker -eq 'Narrator') {-1} elseif ($page.speaker -eq 'Daniel') {0} else {-1}
   $synth.Volume = 100
   $path = Join-Path $folder ($i.ToString()+'.wav')
   $synth.SetOutputToWaveFile($path,$format)
   $builder = New-Object System.Speech.Synthesis.PromptBuilder
   foreach ($paragraph in ($page.narration -split "`n`n")) {
    $builder.StartParagraph(); $builder.AppendText($paragraph); $builder.EndParagraph()
   }
   $synth.Speak($builder)
   $synth.SetOutputToNull()
   $manifest += @{page=$i;speaker=$page.speaker;voice=$voice;rate=$synth.Rate;text=$page.narration;audioSha256=(Get-FileHash -LiteralPath $path -Algorithm SHA256).Hash}
  }
  $manifest | ConvertTo-Json -Depth 4 | Set-Content -Encoding UTF8 (Join-Path $ProjectRoot ('art/'+$set.Folder+'_manifest.json'))
  Write-Output ($set.Story+': '+$pages.Count+' synthetic narrated pages rendered.')
 }
} finally {$synth.Dispose()}
