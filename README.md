# Conexão 4 Café (app Android)

App em .NET MAUI do TCC Conexão 4 Café. Usa a mesma API do site (repositório do TCC, pasta `backend/`).

- Cliente: cardápio, carrinho, finalizar pedido, acompanhar o pedido e perfil.
- Administrador: painel com as vendas do dia, gerenciar pedidos (mudar o status) e cadastrar, editar e excluir produtos.

## Pré-requisitos

- .NET 11 SDK com o workload do MAUI: `dotnet workload install maui-android`
- Android SDK e um emulador (Android Studio ou o Android Device Manager do Visual Studio)
- O back do TCC rodando (veja o README do repositório do TCC)

## Rodar

Com o back no ar e o emulador aberto:

```
cd Conexao4.App
dotnet build -f net11.0-android -t:Run
```

O app chama a API em `http://10.0.2.2:5000`, que é o endereço do PC visto de dentro do emulador.

Usuários de teste: `admin` (abre o painel do administrador) e `cliente`, os dois com a senha `1q2w3E*`. Também dá para criar uma conta nova pela tela de cadastro.

### Celular físico

1. Troque a URL em `Services/ApiConfig.cs` pelo IP do PC na rede (ex.: `http://192.168.0.10:5000`).
2. Suba o back escutando na rede: `dotnet run --urls http://0.0.0.0:5000`.
3. Libere a porta 5000 no firewall do Windows.

### Pasta com acento

Se o caminho do projeto ou do usuário do Windows tiver acento (ex.: `C:\Users\João`), o build do Android falha (aapt2/D8). Para contornar, copie ou crie um atalho da pasta num caminho sem acento (ex.: `mklink /J C:\dev\Conexao4.App <pasta do projeto>`) e rode o build a partir dele, com as variáveis `NUGET_PACKAGES` e `TEMP` também apontando para pastas sem acento.

## Estrutura

```
Conexao4.App/
  Models/     Enums.cs (mesmos valores do back) e Dtos.cs (o que a API manda e recebe)
  Services/   ApiService (HTTP + token), AuthService (login, cadastro, usuário logado),
              TokenStore (SecureStorage), CarrinhoHelper, ServiceHelper
  Pages/      telas (XAML + code-behind)
  AppShell    rotas: splash, login, admin e as abas do cliente
```

## Como o app fala com a API

- **Login:** `POST /connect/token` (usuário e senha, `client_id=Conexao4_App`). O `access_token` e o `refresh_token` ficam no `SecureStorage`.
- **Toda chamada** leva `Authorization: Bearer <token>`. Se o token vencer (401), o app renova com o `refresh_token` e repete a chamada. Se não der, volta para o login.
- **Quem é admin:** depois do login, o app lê `/api/abp/application-configuration` e verifica a permissão `Conexao4.Pedidos.Gerenciar`.
- **Carrinho:** fica salvo no back (itens sem pedido, ligados ao usuário). Por isso é o mesmo carrinho no app e no site, e ele não some se o app fechar.
- **Pedido:** `finalizar-carrinho` transforma o carrinho num pedido. O total é calculado no servidor.
- **Erros:** a mensagem que o back manda (`error.message`) aparece num alerta.

As rotas estão em `docs/API.md` no repositório do TCC.
