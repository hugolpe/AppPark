using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using System.Text.Json.Serialization;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Dispatching;
using Microsoft.Maui.Controls.Xaml;
using System.Globalization;

namespace AppPark
{
    public partial class PlacasPage : ContentPage
    {
        private readonly HttpClient _http;

        // ✅ Guardamos el resultado para usarlo en OnRegistrarClicked
        private StatusResponse ultimoResultado;

        public object SunmiPrinter { get; private set; }

        // Replace this field declaration:
        private CollectionView listaVehiculosCollectionView;
        private CollectionView listaDentroCollectionView;

        // When true, OnCobrarClicked will skip the real HTTP POST and simulate a successful salida.
        private bool _simulateSalidaSuccess = true;

        // When true, OnValidarClicked will skip the HTTP call and return a simulated "Dentro" status.
        // Default false so real validation is used unless the switch enables simulation.
        private bool _simulateValidarResult = false;

        // Replace constructor (use parameterless so XAML/MAUI can instantiate the page)
        public PlacasPage()
        {
            InitializeComponent();
            // Find the CollectionView declared in XAML
            listaVehiculosCollectionView = this.FindByName<CollectionView>("listaVehiculos");
            listaDentroCollectionView = this.FindByName<CollectionView>("listaDentro");
            _http = new HttpClient();
            // Ensure we request JSON explicitly
            _http.DefaultRequestHeaders.Accept.Clear();
            _http.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

            // Wire simulation switches (if present in XAML)
            var swValidar = this.FindByName<Switch>("switchSimularValidar");
            var swSalida = this.FindByName<Switch>("switchSimularSalida");
            if (swValidar != null)
            {
                _simulateValidarResult = swValidar.IsToggled;
                swValidar.Toggled += (s, e) => _simulateValidarResult = e.Value;
            }
            if (swSalida != null)
            {
                _simulateSalidaSuccess = swSalida.IsToggled;
                swSalida.Toggled += (s, e) => _simulateSalidaSuccess = e.Value;
            }
            // Removed: _ = CargarVehiculosAsync();
        }

        private async void OnScanClicked(object sender, EventArgs e)
        {
            if (Shell.Current != null)
                await Shell.Current.GoToAsync("//scanner");
            else
                await DisplayAlert("Error", "Navegación Shell no inicializada.", "OK");
        }

        private async void OnValidarClicked(object sender, EventArgs e)
        {
            string placa = txtPlaca.Text?.Trim();

            if (string.IsNullOrWhiteSpace(placa))
            {
                lblResultado.Text = "Ingrese una placa";
                return;
            }

            try
            {
                StatusResponse result;

                if (_simulateValidarResult)
                {
                    // Simulate a positive "Dentro" response for testing
                    result = new StatusResponse
                    {
                        existe = true,
                        status = "Dentro",
                        fechaEntrada = DateTime.Now.AddHours(-2),
                        dias =0,
                        horas =2,
                        minutos =0,
                        tipo = "Carro",
                        formato = "ABC-123",
                        valido = true,
                        tarifas = new List<TarifaItem>
                        {
                            new TarifaItem { ParkTarId =1, ParkTarNomb = "Tarifa A" }
                        }
                    };

                    // small delay to mimic network
                    await Task.Delay(150);
                }
                else
                {
                    string url = $"https://subpar-overidly-meta.ngrok-free.dev/api/Movimientos/status/{placa}";
                    result = await _http.GetFromJsonAsync<StatusResponse>(url);
                }

                if (result == null)
                {
                    lblResultado.Text = "No se pudo validar la placa";
                    return;
                }

                ultimoResultado = result;

                lblTipo.Text = $"Tipo: {result.tipo}";
                lblFormato.Text = $"Formato: {result.formato}";

                if (ultimoResultado.status == "Dentro")
                {
                    // Show a concise message including tipo and formato so the cobrar action has context
                    lblResultado.Text = $"En parqueadero — Tipo: {result.tipo} — Formato: {result.formato}";
                    lblResultado.TextColor = Colors.Blue;

                    pickerTarifa.IsVisible = false;
                    btnRegistrar.IsVisible = false;
                    // Mostrar el botón de cobro para que el usuario lo confirme manualmente
                    btnCobrarSalida.IsVisible = true;
                }
                else
                {
                    lblResultado.Text = "✅ Vehículo está fuera, listo para registrar entrada";

                    pickerTarifa.IsVisible = true;
                    btnRegistrar.IsVisible = true;
                    // Ocultar botón de cobro cuando se valida una placa fuera
                    btnCobrarSalida.IsVisible = false;

                    pickerTarifa.Items.Clear();
                    if (ultimoResultado.tarifas != null)
                    {
                        foreach (var t in ultimoResultado.tarifas)
                        {
                            pickerTarifa.Items.Add(t.ParkTarNomb);
                        }
                    }

                    await Task.Delay(100); // ayuda en Android a evitar race condition
                    pickerTarifa.Focus();

                }

            }
            catch (Exception ex)
            {
                lblResultado.Text = $"⚠️ Error: {ex.Message}";
                lblResultado.TextColor = Colors.Red;
            }
        }

        private async void OnRegistrarClicked(object sender, EventArgs e)
        {
            if (ultimoResultado == null)
            {
                await DisplayAlert("Error", "Primero valide una placa.", "OK");
                return;
            }

            if (pickerTarifa.SelectedIndex < 0)
            {
                await DisplayAlert("Error", "Debe seleccionar una tarifa.", "OK");
                return;
            }

            string placa = txtPlaca.Text?.Trim().ToUpper();

            string tarifaNombre = pickerTarifa.SelectedItem.ToString();
            var tarifa = ultimoResultado.tarifas.First(t => t.ParkTarNomb == tarifaNombre);

            var payload = new
            {
                Placa = placa,
                ParkMovTarId = tarifa.ParkTarId
            };

            var json = JsonConvert.SerializeObject(payload);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var url = "https://subpar-overidly-meta.ngrok-free.dev/api/Movimientos/nuevo";

            try
            {
                var response = await _http.PostAsync(url, content);

                if (!response.IsSuccessStatusCode)
                {
                    await DisplayAlert("Error", $"Servidor respondió: {response.StatusCode}", "OK");
                    return;
                }

                var resultJson = await response.Content.ReadAsStringAsync();
                Console.WriteLine("✅ Respuesta del servidor:");
                Console.WriteLine(resultJson);

                var ticketData = JsonConvert.DeserializeObject<TicketResponse>(resultJson);

                if (ticketData == null || ticketData.success != true)
                {
                    await DisplayAlert("✅ Éxito", $"Ingreso registrado. Ticket #{ticketData?.ticket}", "OK");
                    return;
                }

                var printer = DependencyService.Get<AppPark.Services.ISunmiPrinterService>();
                printer?.Init();
                printer?.PrintEntrada(placa, ticketData.ticket, DateTime.Now);

                await DisplayAlert("✅ Éxito", $"Ingreso registrado. Ticket #{ticketData.ticket}", "OK");

                // Clear form
                txtPlaca.Text = "";
                pickerTarifa.SelectedIndex = -1;
                pickerTarifa.Items.Clear();
                lblResultado.Text = "";
                lblTipo.Text = "";
                lblFormato.Text = "";
                lblResultado.TextColor = Colors.Blue;
                ultimoResultado = null;
                pickerTarifa.IsVisible = false;
                btnRegistrar.IsVisible = false;
                txtPlaca.Focus();

                // Refresh the list of vehicles inside after a successful registration
                try
                {
                    await CargarVehiculosAsync();
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error refrescando la lista: {ex.Message}");
                }
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", ex.Message, "OK");
            }
        }

        // Nuevo: manejar cobro (reutilizable) y registro de salida
        private async Task<bool> ProcesarCobroAsync()
        {
            if (ultimoResultado == null || ultimoResultado.status != "Dentro")
            {
                await DisplayAlert("Error", "Primero valide una placa que esté dentro.", "OK");
                return false;
            }

            string placa = txtPlaca.Text?.Trim().ToUpper();

            // Try to ensure we have a fechaEntrada even if the status response missed it.
            DateTime? entrada = ultimoResultado.fechaEntrada;
            if (!entrada.HasValue)
            {
                try
                {
                    var listaUrl = "https://subpar-overidly-meta.ngrok-free.dev/api/Movimientos/lista-dentro";
                    var listaFallback = await _http.GetFromJsonAsync<List<VehiculoDentro>>(listaUrl);
                    var match = listaFallback?.FirstOrDefault(x => string.Equals(x.placa, placa, StringComparison.OrdinalIgnoreCase));
                    if (match != null)
                    {
                        if (match.fechaEntrada.HasValue)
                            entrada = match.fechaEntrada;
                        else if (match.cfechaEntradaUtc.HasValue)
                            entrada = DateTime.SpecifyKind(match.cfechaEntradaUtc.Value, DateTimeKind.Utc);
                        else if (!string.IsNullOrWhiteSpace(match.fechaEntradaUtcIso) &&
                                 DateTime.TryParse(match.fechaEntradaUtcIso, null, DateTimeStyles.RoundtripKind, out var parsed))
                            entrada = DateTime.SpecifyKind(parsed, DateTimeKind.Utc);

                        if (entrada.HasValue)
                            ultimoResultado.fechaEntrada = entrada; // persist for later use in this session
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Warning: could not get fechaEntrada from lista-dentro: {ex.Message}");
                }
            }

            if (entrada == null)
            {
                await DisplayAlert("Error", "Fecha de entrada no disponible.", "OK");
                return false;
            }

            var ahora = DateTime.Now;
            var tiempo = ahora - entrada.Value;

            // Compute hours to charge (used both for fallback calculation and the confirmation message)
            int horasCobrar = Math.Max(1, (int)Math.Ceiling(tiempo.TotalHours));

            // First try to ask the API to calculate the exact amount for this movement.
            decimal total =0m;
            int movementId =0;
            try
            {
                // Try to find the movement id from lista-dentro
                var listaUrl = "https://subpar-overidly-meta.ngrok-free.dev/api/Movimientos/lista-dentro";
                var lista = await _http.GetFromJsonAsync<List<ListaDentroItem>>(listaUrl);
                if (lista != null)
                {
                    var match = lista.FirstOrDefault(x => string.Equals(x.placa, placa, StringComparison.OrdinalIgnoreCase));
                    if (match != null)
                        movementId = match.id;
                }

                if (movementId >0)
                {
                    var calcUrl = $"https://subpar-overidly-meta.ngrok-free.dev/api/Movimientos/calcular/{movementId}";
                    var calc = await _http.GetFromJsonAsync<CalculoResult>(calcUrl);
                    if (calc != null)
                    {
                        total = calc.monto;
                    }
                }
            }
            catch (Exception ex)
            {
                // ignore and fallback to local calculation
                Console.WriteLine($"Error obteniendo cálculo desde API: {ex.Message}");
            }

            // Fallback local calculation if API didn't provide a total
            if (total <=0m)
            {
                // Regla de ejemplo: primera hora =2000, horas adicionales =1000
                decimal primeraHora =2000m;
                decimal adicionalPorHora =1000m;
                total = primeraHora + (horasCobrar -1) * adicionalPorHora;
            }

            // Include tipo and formato in the confirmation message
            string tipoText = ultimoResultado?.tipo ?? string.Empty;
            string formatoText = ultimoResultado?.formato ?? string.Empty;

            bool confirmar = await DisplayAlert("Cobrar salida",
                $"Placa: {placa}\nTipo: {tipoText}\nFormato: {formatoText}\nTiempo: {tiempo.Hours}h {tiempo.Minutes}m\nHoras cobradas: {horasCobrar}\nTotal: {total:C}",
                "Cobrar", "Cancelar");

            if (!confirmar)
                return false;

            string recibidoStr = await DisplayPromptAsync("Pago", $"Ingrese monto recibido (Total {total:C}):", initialValue: total.ToString(), maxLength:10, keyboard: Keyboard.Numeric);
            if (string.IsNullOrWhiteSpace(recibidoStr))
                return false;

            if (!decimal.TryParse(recibidoStr, out decimal recibido))
            {
                await DisplayAlert("Error", "Monto inválido.", "OK");
                return false;
            }

            if (recibido < total)
            {
                await DisplayAlert("Error", "Monto insuficiente.", "OK");
                return false;
            }

            decimal cambio = recibido - total;

            // Llamada al endpoint de salida (ajusta la URL si tu API es diferente)
            var payload = new
            {
                Placa = placa,
                Pago = recibido,
                Monto = total
            };

            var json = JsonConvert.SerializeObject(payload);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var url = "https://subpar-overidly-meta.ngrok-free.dev/api/Movimientos/salida";

            try
            {
                if (_simulateSalidaSuccess)
                {
                    // Simular una llamada exitosa al servidor
                    await Task.Delay(250);

                    // Simular impresión si existe el servicio
                    var printer = DependencyService.Get<AppPark.Services.ISunmiPrinterService>();
                    printer?.Init();
                    printer?.PrintEntrada(placa,0, entrada.Value); // uso temporal

                    await DisplayAlert("Salida registrada (simulado)", $"Pago recibido: {recibido:C}\nCambio: {cambio:C}", "OK");

                    // Refresh list
                    await CargarVehiculosAsync();

                    // Limpiar UI
                    txtPlaca.Text = string.Empty;
                    txtPlaca.Unfocus();

                    // Reset labels and state
                    lblResultado.Text = string.Empty;
                    lblTipo.Text = string.Empty;
                    lblFormato.Text = string.Empty;
                    lblResultado.TextColor = Colors.Blue;
                    ultimoResultado = null;

                    // Hide action buttons and tarifa picker
                    btnCobrarSalida.IsVisible = false;
                    btnRegistrar.IsVisible = false;
                    pickerTarifa.IsVisible = false;
                    pickerTarifa.SelectedIndex = -1;
                    pickerTarifa.Items.Clear();

                    return true;
                }

                var response = await _http.PostAsync(url, content);
                if (!response.IsSuccessStatusCode)
                {
                    await DisplayAlert("Error", $"Servidor respondió: {response.StatusCode}", "OK");
                    return false;
                }

                // Opcional: imprimir ticket de salida si existe servicio
                var printerReal = DependencyService.Get<AppPark.Services.ISunmiPrinterService>();
                printerReal?.Init();
                printerReal?.PrintEntrada(placa,0, entrada.Value); // adaptar PrintSalida si existe

                await DisplayAlert("Salida registrada", $"Pago recibido: {recibido:C}\nCambio: {cambio:C}", "OK");

                // Refresh list
                await CargarVehiculosAsync();

                // Limpiar UI
                txtPlaca.Text = string.Empty;
                txtPlaca.Unfocus();

                // Reset labels and state
                lblResultado.Text = string.Empty;
                lblTipo.Text = string.Empty;
                lblFormato.Text = string.Empty;
                lblResultado.TextColor = Colors.Blue;
                ultimoResultado = null;

                // Hide action buttons and tarifa picker
                btnCobrarSalida.IsVisible = false;
                btnRegistrar.IsVisible = false;
                pickerTarifa.IsVisible = false;
                pickerTarifa.SelectedIndex = -1;
                pickerTarifa.Items.Clear();

                return true;
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", ex.Message, "OK");
                return false;
            }
        }

        // Button handler now calls the reusable method
        private async void OnCobrarClicked(object sender, EventArgs e)
        {
            await ProcesarCobroAsync();
        }

        public class TicketResponse
        {
            public bool success { get; set; }
            public int ticket { get; set; }
            public string placa { get; set; }
            public string tipoVehiculo { get; set; }
            public string fechaEntrada { get; set; }
        }

        public class StatusResponse
        {
            public bool existe { get; set; }
            public string status { get; set; }
            public DateTime? fechaEntrada { get; set; }
            public DateTime? fechaSalida { get; set; }
            public int dias { get; set; }
            public int horas { get; set; }
            public int minutos { get; set; }
            public string tipo { get; set; }
            public string formato { get; set; }
            public bool valido { get; set; }
            public string error { get; set; }
            public List<TarifaItem> tarifas { get; set; }
        }

        public class TarifaItem
        {
            public int ParkTarId { get; set; }
            public string ParkTarNomb { get; set; }
        }

        private void txtPlaca_TextChanged(object sender, TextChangedEventArgs e)
        {
            var entry = (Entry)sender;
            var upper = e.NewTextValue?.ToUpper();
            if (entry.Text != upper)
            {
                entry.Text = upper;
            }
        }

        // DTO that matches the API response for the "lista-dentro" endpoint.
        public class VehiculoDentro
        {
            [JsonPropertyName("placa")]
            public string placa { get; set; }

            // Server may return date in different fields/names:
            [JsonPropertyName("fechaEntrada")]
            public DateTime? fechaEntrada { get; set; }

            // Some endpoints return a DateTime field under a different name
            [JsonPropertyName("cfechaEntradaUtc")]
            public DateTime? cfechaEntradaUtc { get; set; }

            // Or the server may return an ISO string:
            [JsonPropertyName("fechaEntradaUtcIso")]
            public string fechaEntradaUtcIso { get; set; }

            [JsonPropertyName("horas")]
            public int horas { get; set; }

            [JsonPropertyName("minutos")]
            public int minutos { get; set; }

            // Optional: tipo returned by the API (e.g., "Carro", "Moto"). Add to support summary grouping.
            [JsonPropertyName("tipo")]
            public string tipo { get; set; }
        }

        // Lightweight DTO for lista-dentro items (we only need id and placa here)
        private class ListaDentroItem
        {
            public int id { get; set; }
            public string placa { get; set; }
        }

        // DTO for the calcular/{id} response (only need monto)
        private class CalculoResult
        {
            public decimal monto { get; set; }
        }

        // Load vehicles from API and bind to the CollectionView declared in XAML (listaDentro).
        // Now returns Task so callers can await it to ensure the UI is updated after registration.
        private async Task CargarVehiculosAsync()
        {
            string url = "https://subpar-overidly-meta.ngrok-free.dev/api/Movimientos/lista-dentro";
            try
            {
                Console.WriteLine($"CargarVehiculosAsync: calling {url}");

                // Get raw response so we can log it for debugging
                string raw;
                try
                {
                    raw = await _http.GetStringAsync(url);
                    Console.WriteLine($"CargarVehiculosAsync: raw response length = {raw?.Length ?? 0}");
                    // Optional: log a short prefix to avoid huge logs
                    Console.WriteLine($"CargarVehiculosAsync: raw[0..200] = {(raw?.Length > 200 ? raw.Substring(0,200) : raw)}");
                }
                catch (Exception exHttp)
                {
                    Console.WriteLine($"CargarVehiculosAsync: HTTP GET failed: {exHttp.Message}");
                    raw = null;
                }

                List<VehiculoDentro> items = null;

                if (!string.IsNullOrWhiteSpace(raw))
                {
                    try
                    {
                        var opts = new System.Text.Json.JsonSerializerOptions
                        {
                            PropertyNameCaseInsensitive = true,
                            AllowTrailingCommas = true
                        };
                        items = System.Text.Json.JsonSerializer.Deserialize<List<VehiculoDentro>>(raw, opts);
                        Console.WriteLine($"CargarVehiculosAsync: deserialized items = {items?.Count ?? 0}");
                    }
                    catch (Exception exDeser)
                    {
                        Console.WriteLine($"CargarVehiculosAsync: JSON deserialize error: {exDeser.Message}");
                        items = null;
                    }
                }

                // If GetStringAsync failed or deserialization failed, try GetFromJsonAsync as a fallback
                if (items == null)
                {
                    try
                    {
                        var lista = await _http.GetFromJsonAsync<List<VehiculoDentro>>(url);
                        items = lista ?? new List<VehiculoDentro>();
                        Console.WriteLine($"CargarVehiculosAsync: GetFromJsonAsync returned {items.Count} items");
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"CargarVehiculosAsync: GetFromJsonAsync failed: {ex.Message}");
                        items = new List<VehiculoDentro>();
                    }
                }

                // NOTE: removed DEBUG fallback that injected sample items.
                // If items.Count == 0 we now show the real empty state instead of fake samples.

                // Normalize and compute elapsed
                foreach (var it in items)
                {
                    if (!it.fechaEntrada.HasValue)
                    {
                        if (it.cfechaEntradaUtc.HasValue)
                            it.fechaEntrada = DateTime.SpecifyKind(it.cfechaEntradaUtc.Value, DateTimeKind.Utc);
                        else if (!string.IsNullOrWhiteSpace(it.fechaEntradaUtcIso)
                            && DateTime.TryParse(it.fechaEntradaUtcIso, null, DateTimeStyles.RoundtripKind, out var parsed))
                            it.fechaEntrada = DateTime.SpecifyKind(parsed, DateTimeKind.Utc);
                    }

                    if (it.fechaEntrada.HasValue)
                    {
                        try
                        {
                            DateTime entrada = it.fechaEntrada.Value;
                            DateTime entradaLocal = entrada.Kind == DateTimeKind.Local
                                ? entrada
                                : (entrada.Kind == DateTimeKind.Utc ? entrada.ToLocalTime() : DateTime.SpecifyKind(entrada, DateTimeKind.Utc).ToLocalTime());

                            var elapsed = DateTime.Now - entradaLocal;
                            if (elapsed.TotalSeconds < 0) elapsed = TimeSpan.Zero;
                            it.horas = (int)elapsed.TotalHours;
                            it.minutos = elapsed.Minutes;
                        }
                        catch { }
                    }

                    if (string.IsNullOrWhiteSpace(it.tipo) && !string.IsNullOrWhiteSpace(it.placa))
                        it.tipo = DetectarTipoPorUltimoCaracterFromPlaca(it.placa);
                }

                var groups = items.GroupBy(v => string.IsNullOrWhiteSpace(v.tipo) ? "Desconocido" : v.tipo)
                                  .Select(g => new { Tipo = g.Key, Count = g.Count() })
                                  .OrderByDescending(g => g.Count)
                                  .ToList();

                string summaryText = groups.Count == 0
                    ? "Sin vehículos dentro"
                    : $"Total: {items.Count} — {string.Join(" ", groups.Select(g => $"{g.Tipo}: {g.Count}"))}";

                // Use the XAML-generated field 'listaDentro' if available; fallback to the FindByName reference
                var target = this.listaDentro ?? this.FindByName<CollectionView>("listaDentro") ?? listaDentroCollectionView;

                // Update UI on UI thread
                Dispatcher.Dispatch(() =>
                {
                    if (target != null)
                    {
                        target.ItemsSource = items;
                        if (items.Count == 0)
                        {
                            target.EmptyView = new Label
                            {
                                Text = "No hay vehículos dentro",
                                HorizontalOptions = LayoutOptions.Center,
                                VerticalOptions = LayoutOptions.Center,
                                TextColor = Microsoft.Maui.Graphics.Colors.Gray
                            };
                        }
                        else
                        {
                            target.EmptyView = null;
                        }
                    }
                    else
                    {
                        Console.WriteLine("CargarVehiculosAsync: target CollectionView is null");
                    }

                    try
                    {
                        if (lblResumen != null) lblResumen.Text = summaryText;
                    }
                    catch { }
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"CargarVehiculosAsync: unexpected error: {ex.Message}");
                Dispatcher.Dispatch(() =>
                {
                    try { if (lblResumen != null) lblResumen.Text = "Error cargando vehículos."; } catch { }
                });
            }
        }

        public class VehiculoInfo
        {
            public string Placa { get; set; }
            public string Tipo { get; set; } // Carro, Moto, etc.
        }

        // Detect type by last char as in server logic: letter => Moto, digit => Carro
        private string DetectarTipoPorUltimoCaracterFromPlaca(string placa)
        {
            if (string.IsNullOrWhiteSpace(placa))
                return "Desconocido";
            var p = placa.Trim();
            var ultimo = p[p.Length -1];
            if (char.IsLetter(ultimo)) return "Moto";
            if (char.IsDigit(ultimo)) return "Carro";
            return "Desconocido";
        }

        // Helper to produce a formato string from a placa (e.g., ABC-123 -> XXX-000)
        private string GetFormatoFromPlaca(string placa)
        {
            if (string.IsNullOrWhiteSpace(placa))
                return string.Empty;

            var sb = new StringBuilder();
            foreach (var c in placa.Trim())
            {
                if (char.IsLetter(c)) sb.Append('X');
                else if (char.IsDigit(c)) sb.Append('0');
                else sb.Append(c);
            }
            return sb.ToString();
        }

        // Add this override near the top of the class (after constructor)
        protected override void OnAppearing()
        {
            base.OnAppearing();
            // call without awaiting so UI can appear quickly; method logs and updates UI
            _ = CargarVehiculosAsync();
        }
    }
}
