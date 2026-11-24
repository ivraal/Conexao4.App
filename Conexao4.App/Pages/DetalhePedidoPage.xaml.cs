using Microsoft.Maui.Controls.Shapes;

namespace Conexao4.App.Pages;

public partial class DetalhePedidoPage : ContentPage
{
    // Etapas normais de um pedido, na ordem (Cancelado fica de fora: aparece como aviso)
    private static readonly StatusPedido[] Etapas =
    {
        StatusPedido.Pendente,
        StatusPedido.Confirmado,
        StatusPedido.EmPreparo,
        StatusPedido.Pronto,
        StatusPedido.Entregue
    };

    private readonly int _pedidoId;
    private readonly IDispatcherTimer _timer;
    private bool _carregando;
    private bool _cancelando;

    public DetalhePedidoPage(int pedidoId)
    {
        InitializeComponent();

        _pedidoId = pedidoId;
        Title = $"Pedido #{pedidoId}";

        // A cozinha muda o status pelo painel admin; a tela confere de novo a cada 15 s
        _timer = Dispatcher.CreateTimer();
        _timer.Interval = TimeSpan.FromSeconds(15);
        _timer.Tick += async (_, _) => await CarregarAsync(silencioso: true);
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await CarregarAsync();
    }

    // O timer só roda com a tela aberta
    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        _timer.Stop();
    }

    private async void AtualizarView_Refreshing(object? sender, EventArgs e)
    {
        await CarregarAsync();
        AtualizarView.IsRefreshing = false;
    }

    // GET /api/app/pedido/{id}
    // silencioso: usado pelo timer, não mostra alerta se a rede falhar uma vez
    private async Task CarregarAsync(bool silencioso = false)
    {
        if (_carregando)
            return;

        _carregando = true;
        try
        {
            var pedido = await ServiceHelper.Api.GetAsync<PedidoDto>($"/api/app/pedido/{_pedidoId}");
            Mostrar(pedido);
        }
        catch (Exception ex)
        {
            if (!silencioso)
                await ServiceHelper.MostrarErroAsync(ex);
        }
        finally
        {
            _carregando = false;
            CarregandoIndicator.IsRunning = false;
            CarregandoIndicator.IsVisible = false;
        }
    }

    private void Mostrar(PedidoDto pedido)
    {
        ConteudoStack.IsVisible = true;

        NumeroLabel.Text = pedido.NumeroTexto;
        DataLabel.Text = pedido.DataTexto;

        StatusLabel.Text = pedido.StatusTexto;
        StatusLabel.TextColor = pedido.CorTextoStatus;
        StatusBorder.BackgroundColor = pedido.CorFundoStatus;

        MontarLinhaDoTempo(pedido.Status);

        BindableLayout.SetItemsSource(ItensStack, pedido.Itens);
        TotalLabel.Text = pedido.TotalFormatado;

        PagamentoLabel.Text = $"Pagamento: {pedido.FormaPagamento.Texto()}";
        ModalidadeLabel.Text = $"Modalidade: {pedido.TipoPedido.Texto()}";
        ObservacaoLabel.Text = $"Observações: {(string.IsNullOrWhiteSpace(pedido.Observacao) ? "Nenhuma" : pedido.Observacao)}";

        // O back só deixa o cliente cancelar enquanto está Pendente
        CancelarButton.IsVisible = pedido.Status == StatusPedido.Pendente;

        // Entregue e Cancelado não mudam mais: não precisa ficar consultando
        bool finalizado = pedido.Status is StatusPedido.Entregue or StatusPedido.Cancelado;
        AtualizacaoLabel.IsVisible = !finalizado;
        if (finalizado)
            _timer.Stop();
        else if (!_timer.IsRunning)
            _timer.Start();
    }

    // Uma linha por etapa: bolinha + nome. Etapas já passadas ficam laranja.
    private void MontarLinhaDoTempo(StatusPedido status)
    {
        LinhaTempoStack.Children.Clear();

        bool cancelado = status == StatusPedido.Cancelado;
        CanceladoBorder.IsVisible = cancelado;
        LinhaTempoStack.IsVisible = !cancelado;
        if (cancelado)
            return;

        int atual = Array.IndexOf(Etapas, status);

        for (int i = 0; i < Etapas.Length; i++)
        {
            bool feita = i <= atual;
            bool ehAtual = i == atual;
            var cor = feita ? Color.FromArgb("#E87508") : Color.FromArgb("#D9CABB");

            var linha = new Grid
            {
                ColumnDefinitions = { new ColumnDefinition(28), new ColumnDefinition(GridLength.Star) },
                RowDefinitions = { new RowDefinition(GridLength.Auto), new RowDefinition(i < Etapas.Length - 1 ? 18 : 0) },
                ColumnSpacing = 10
            };

            var bolinha = new Ellipse
            {
                WidthRequest = ehAtual ? 18 : 14,
                HeightRequest = ehAtual ? 18 : 14,
                Fill = cor,
                HorizontalOptions = LayoutOptions.Center,
                VerticalOptions = LayoutOptions.Center
            };
            linha.Add(bolinha, 0, 0);

            linha.Add(new Label
            {
                Text = Etapas[i].Texto(),
                FontSize = 15,
                FontAttributes = ehAtual ? FontAttributes.Bold : FontAttributes.None,
                TextColor = feita ? Color.FromArgb("#321B10") : Color.FromArgb("#9C8B7F"),
                VerticalOptions = LayoutOptions.Center
            }, 1, 0);

            // Tracinho ligando até a próxima etapa
            if (i < Etapas.Length - 1)
            {
                linha.Add(new BoxView
                {
                    WidthRequest = 2,
                    Color = i < atual ? cor : Color.FromArgb("#D9CABB"),
                    HorizontalOptions = LayoutOptions.Center
                }, 0, 1);
            }

            LinhaTempoStack.Children.Add(linha);
        }
    }

    // POST /api/app/pedido/{id}/cancelar
    private async void Cancelar_Clicked(object? sender, EventArgs e)
    {
        if (_cancelando)
            return;

        bool confirmar = await DisplayAlertAsync(
            "Cancelar pedido",
            "Tem certeza que deseja cancelar este pedido?",
            "Sim, cancelar",
            "Não");

        if (!confirmar)
            return;

        _cancelando = true;
        CancelarButton.IsEnabled = false;
        try
        {
            var pedido = await ServiceHelper.Api.PostAsync<PedidoDto>($"/api/app/pedido/{_pedidoId}/cancelar");
            Mostrar(pedido);
        }
        catch (Exception ex)
        {
            // Ex.: a cozinha confirmou o pedido no meio tempo. Recarrega pra mostrar o status real.
            await ServiceHelper.MostrarErroAsync(ex);
            await CarregarAsync(silencioso: true);
        }
        finally
        {
            _cancelando = false;
            CancelarButton.IsEnabled = true;
        }
    }
}
