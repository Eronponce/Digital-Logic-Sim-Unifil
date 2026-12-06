# Release v2.3.2 — 2026-12-05

O servidor ganhou endereço fixo: **https://api.eron.lol** (domínio próprio + túnel Cloudflare
nomeado). O app passa a usar esse endereço direto, sem consultar o GitHub ao abrir.

## O que muda

- `CloudConfig`: endereço padrão = `https://api.eron.lol` (login em `/auth/v1`, dados em `/api`).
  Os endereços `*.trycloudflare.com` antigos saíram do app.
- `MirrorConfigProvider`: o app **não baixa mais** o `config.json` do repo
  `Eronponce/logisim-config` toda vez que abre. Em sala, com a turma inteira na mesma rede, isso
  podia esbarrar no limite do GitHub (60 consultas por hora sem login).
- O `config.json` continua como **reserva**: se o servidor não responder (falha de conexão), o
  app consulta o arquivo uma vez e, se ele apontar para outro endereço, usa esse até fechar. Dá
  para mudar o servidor de lugar numa emergência sem lançar versão nova.
- O cache antigo do endereço (`PlayerPrefs` `logisim_base_url`) não é mais lido.

## Precisa atualizar?

Não é obrigatório: a v2.3.1 também encontra o endereço novo, pelo GitHub. A v2.3.2 deixa o app
independente do GitHub no uso normal.

## Download

- Instalador: `DigitalLogicSim-Unifil-Setup-v2.3.2-turma.exe`
- Portátil: `Digital-Logic-Sim-Unifil-Windows-v2.3.2-turma.zip`
