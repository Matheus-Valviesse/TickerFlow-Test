# 🛡️ TickerFlow

![.NET](https://img.shields.io/badge/.NET-10.0-512BD4?style=flat&logo=dotnet)
![Status](https://img.shields.io/badge/Status-Concluído-brightgreen)

> Monitor de ativos da B3 via console. Simples, robusto e configurável.

## 📸 Preview
<img width="302" height="405" alt="iPad mini 8 3 - 1 (1)" src="https://github.com/user-attachments/assets/d54931af-ea57-4f37-8e8f-5176fa334b02" />


## 💡 A Lógica por trás
Este projeto vai além de um simples `while(true)`. O foco foi resolver os problemas comuns de bots de monitoramento:

* **Nada de Drift (Atraso Acumulado):** Sabe quando o bot deveria rodar a cada 4min , mas acaba rodando a cada 4m e 1s por causa do tempo da requisição e aumenta gradativamente a cada execução. Eu resolvi isso. Usei um `Stopwatch` para calcular o tempo exato de processamento e descontar do `Task.Delay`. O ciclo é matemático.
* **Zero Spam:** Ninguém merece 50 e-mails iguais. Implementei uma lógica de estado que só dispara o alerta quando a recomendação **muda** (de `AGUARDAR` para `COMPRAR`, por exemplo).
* **Tratamento de Erros:** Se a API da Brapi cair ou a internet oscilar, o programa não fecha na cara do usuário. Ele loga o erro, respira e tenta de novo no próximo ciclo.
* **Segurança:** Nada de senhas no código. Tudo via `appsettings.json`.

## 🛠️ Stack
* **C# / .NET 10**
* **Spectre.Console:** Para deixar a tabela do terminal legível e organizada.
* **MailKit:** Para envio de e-mails via SMTP (Gmail/Outlook).
* **Brapi.dev:** API utilizada para cotações.

## ⚙️ Como Rodar

### Pré-requisitos
1.  .NET SDK instalado.
2.  Uma conta de e-mail com "Senha de App" ativa (necessário para o Google não bloquear o envio).

### Passo a Passo

1. Clone o projeto:
```bash
git clone [https://github.com/Matheus-Valviesse/TickerFlow.git](https://github.com/Matheus-Valviesse/TickerFlow.git)
cd TickerFlow
