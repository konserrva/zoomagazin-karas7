using System.Diagnostics;
using System.Net;
using System.Net.Http.Json;

namespace ZooDesk;

public partial class Form1 : Form
{
    // Один HttpClient на всё окно (занятие 15, п. 4.1).
    // Адрес — из launchSettings.json сервиса ZooShopApi (профиль http)!
    private readonly HttpClient _http = new()
    {
        BaseAddress = new Uri("http://localhost:5201/"),
        Timeout = TimeSpan.FromSeconds(10),
    };

    // «Пульт» отмены текущей загрузки (занятие 14, п. 4.4)
    private CancellationTokenSource? _loadCts;

    // Постраничный вывод: сколько записей на странице и где мы сейчас
    private const int PageSize = 50;
    private int _page = 1;
    private int _totalPages = 1;

    public Form1()
    {
        InitializeComponent();
        SetupHelp();
        SetBusy(false);
    }

    // ===== Задание 2. Загрузка списка =====

    private async Task<PagedResult<ProductListItem>> LoadProductsAsync(
        int page, CancellationToken cancellationToken)
    {
        // Искусственная задержка из практической работы №5 уменьшена с 2000 до 50 мс:
        // иначе замер показывает задержку, а не работу программы (практическая работа №7).
        await Task.Delay(50, cancellationToken);

        PagedResult<ProductListItem>? result =
            await _http.GetFromJsonAsync<PagedResult<ProductListItem>>(
                $"api/products?page={page}&pageSize={PageSize}",
                cancellationToken);
        return result ?? new PagedResult<ProductListItem>();
    }

    private async void loadButton_Click(object sender, EventArgs e)
    {
        using var cts = new CancellationTokenSource();
        _loadCts = cts;
        SetBusy(true, "Загрузка...");

        try
        {
            // Замер 1: запрос к серверу (сеть + разбор JSON)
            var queryTimer = Stopwatch.StartNew();
            PagedResult<ProductListItem> result =
                await LoadProductsAsync(_page, cts.Token);
            queryTimer.Stop();

            // Замер 2: привязка данных к таблице
            var gridTimer = Stopwatch.StartNew();
            productsGrid.DataSource = result.Items;
            SetupGridHeaders();
            gridTimer.Stop();

            _totalPages = Math.Max(1,
                (int)Math.Ceiling(result.Total / (double)PageSize));
            _page = Math.Min(_page, _totalPages);
            UpdatePager();

            statusLabel.Text = $"Всего: {result.Total} | на странице: {result.Items.Count} | запрос {queryTimer.ElapsedMilliseconds} мс | таблица {gridTimer.ElapsedMilliseconds} мс";
        }
        catch (OperationCanceledException) when (cts.IsCancellationRequested)
        {
            statusLabel.Text = "Загрузка отменена пользователем";
        }
        catch (TaskCanceledException)
        {
            statusLabel.Text = "Сервер не ответил вовремя";
            ShowWarning("Сервер не ответил за 10 секунд. Попробуйте позже.");
        }
        catch (HttpRequestException ex)
        {
            statusLabel.Text = "Нет связи с сервером";
            ShowWarning("Нет связи с сервером. Проверьте, запущен ли " +
                "сервис." + Environment.NewLine + ex.Message);
        }
        finally
        {
            _loadCts = null;
            SetBusy(false);
        }
    }

    // ===== Задание 5. Отмена =====

    private void cancelButton_Click(object sender, EventArgs e)
    {
        _loadCts?.Cancel();
    }

    // ===== Задание 3. ЭКСПЕРИМЕНТ: так делать НЕЛЬЗЯ! =====

    private void syncLoadButton_Click(object sender, EventArgs e)
    {
        statusLabel.Text = "Синхронная загрузка...";
        PagedResult<ProductListItem> result =
            LoadProductsAsync(_page, CancellationToken.None).Result;
        productsGrid.DataSource = result.Items;   // сюда выполнение не дойдёт
    }

    // ===== Задание 4. Добавление записи =====

    private async void addButton_Click(object sender, EventArgs e)
    {
        errorProvider.Clear();   // убрать значки прошлой попытки

        // Защита в окне: не отправляем запрос, если название пустое
        if (string.IsNullOrWhiteSpace(nameTextBox.Text))
        {
            errorProvider.SetError(nameTextBox, "Укажите название");
            nameTextBox.Focus();
            return;
        }

        var request = new
        {
            Name = nameTextBox.Text.Trim(),
            Category = categoryTextBox.Text.Trim(),
            Price = priceNumeric.Value,
            Stock = (int)stockNumeric.Value,
        };

        bool added = false;
        SetBusy(true, "Сохранение...");

        try
        {
            HttpResponseMessage response =
                await _http.PostAsJsonAsync("api/products", request);

            if (response.IsSuccessStatusCode)
            {
                Product? created =
                    await response.Content.ReadFromJsonAsync<Product>();
                statusLabel.Text = $"Добавлен товар № {created?.Id}";
                nameTextBox.Clear();
                categoryTextBox.Clear();
                added = true;
            }
            else if (response.StatusCode == HttpStatusCode.BadRequest)
            {
                statusLabel.Text = "Данные не прошли проверку";
                ValidationProblem? problem = await response.Content
                    .ReadFromJsonAsync<ValidationProblem>();
                ShowFieldErrors(problem);
                ShowWarning(FormatValidationErrors(problem));
            }
            else if (response.StatusCode == HttpStatusCode.Conflict)
            {
                // Нарушено бизнес-правило сервиса (название должно быть уникальным)
                statusLabel.Text = "Операция не выполнена";
                ShowWarning(await response.Content.ReadAsStringAsync());
            }
            else
            {
                int code = (int)response.StatusCode;
                statusLabel.Text = $"Ошибка сервера: {code}";
                ShowWarning("Сервер не смог сохранить данные. " +
                    "Попробуйте позже.");
            }
        }
        catch (TaskCanceledException)
        {
            statusLabel.Text = "Сервер не ответил вовремя";
            ShowWarning("Сервер не ответил за 10 секунд. Попробуйте позже.");
        }
        catch (HttpRequestException ex)
        {
            statusLabel.Text = "Нет связи с сервером";
            ShowWarning("Нет связи с сервером. Проверьте, запущен ли " +
                "сервис." + Environment.NewLine + ex.Message);
        }
        finally
        {
            SetBusy(false);
        }

        if (added)
            loadButton.PerformClick();   // обновить таблицу
    }

    // ===== Задание 7 (дополнительно). Удаление выбранного товара =====

    private async void deleteButton_Click(object sender, EventArgs e)
    {
        if (productsGrid.CurrentRow?.DataBoundItem is not ProductListItem selected)
        {
            ShowWarning("Выберите товар в таблице.");
            return;
        }

        // Контроль пользователя: спрашиваем подтверждение
        DialogResult answer = MessageBox.Show(
            $"Удалить товар «{selected.Name}»?", "Зоомагазин «Карась»",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (answer != DialogResult.Yes)
            return;

        bool deleted = false;
        SetBusy(true, "Удаление...");

        try
        {
            HttpResponseMessage response =
                await _http.DeleteAsync($"api/products/{selected.Id}");

            if (response.StatusCode == HttpStatusCode.NoContent)
            {
                statusLabel.Text = $"Удалён товар № {selected.Id}";
                deleted = true;
            }
            else if (response.StatusCode == HttpStatusCode.NotFound)
            {
                statusLabel.Text = "Товар уже удалён";
                ShowWarning("Такого товара уже нет на сервере.");
                deleted = true;   // список всё равно стоит обновить
            }
            else
            {
                int code = (int)response.StatusCode;
                statusLabel.Text = $"Ошибка сервера: {code}";
                ShowWarning("Сервер не смог удалить товар. " +
                    "Попробуйте позже.");
            }
        }
        catch (TaskCanceledException)
        {
            statusLabel.Text = "Сервер не ответил вовремя";
            ShowWarning("Сервер не ответил за 10 секунд. Попробуйте позже.");
        }
        catch (HttpRequestException ex)
        {
            statusLabel.Text = "Нет связи с сервером";
            ShowWarning("Нет связи с сервером. Проверьте, запущен ли " +
                "сервис." + Environment.NewLine + ex.Message);
        }
        finally
        {
            SetBusy(false);
        }

        if (deleted)
            loadButton.PerformClick();   // обновить таблицу
    }

    // ===== Страницы списка (практическая работа №7) =====

    private void prevButton_Click(object sender, EventArgs e)
    {
        if (_page > 1)
        {
            _page--;
            loadButton.PerformClick();
        }
    }

    private void nextButton_Click(object sender, EventArgs e)
    {
        if (_page < _totalPages)
        {
            _page++;
            loadButton.PerformClick();
        }
    }

    private void UpdatePager()
    {
        pageLabel.Text = $"Страница {_page} из {_totalPages}";
    }

    // ===== Карточка товара: полные данные (с остатком) по двойному щелчку =====

    private async void productsGrid_CellDoubleClick(
        object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0 ||
            productsGrid.Rows[e.RowIndex].DataBoundItem is not ProductListItem selected)
            return;

        SetBusy(true, "Загрузка карточки...");

        try
        {
            HttpResponseMessage response =
                await _http.GetAsync($"api/products/{selected.Id}");

            if (response.StatusCode == HttpStatusCode.NotFound)
            {
                statusLabel.Text = "Товар уже удалён";
                ShowWarning("Такого товара уже нет на сервере.");
            }
            else if (response.IsSuccessStatusCode)
            {
                Product? product =
                    await response.Content.ReadFromJsonAsync<Product>();
                if (product is not null)
                {
                    statusLabel.Text = "Карточка товара открыта";
                    MessageBox.Show(
                        $"Название: {product.Name}" + Environment.NewLine +
                        $"Категория: {product.Category}" + Environment.NewLine +
                        $"Цена: {product.Price} руб." + Environment.NewLine +
                        $"Остаток на складе: {product.Stock} шт.",
                        "Карточка товара",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            else
            {
                int code = (int)response.StatusCode;
                statusLabel.Text = $"Ошибка сервера: {code}";
                ShowWarning("Сервер не смог показать карточку товара. " +
                    "Попробуйте позже.");
            }
        }
        catch (TaskCanceledException)
        {
            statusLabel.Text = "Сервер не ответил вовремя";
            ShowWarning("Сервер не ответил за 10 секунд. Попробуйте позже.");
        }
        catch (HttpRequestException ex)
        {
            statusLabel.Text = "Нет связи с сервером";
            ShowWarning("Нет связи с сервером. Проверьте, запущен ли " +
                "сервис." + Environment.NewLine + ex.Message);
        }
        finally
        {
            SetBusy(false);
        }
    }

    // ===== Справка в момент работы: подсказки, примеры, F1 =====

    private void SetupHelp()
    {
        // 1. Всплывающие подсказки при наведении мыши
        toolTip.SetToolTip(loadButton,
            "Получить с сервера актуальный список товаров");
        toolTip.SetToolTip(cancelButton,
            "Прервать загрузку, если сервер долго не отвечает");
        toolTip.SetToolTip(syncLoadButton,
            "Учебный эксперимент: окно зависнет. Не нажимайте при работе!");
        toolTip.SetToolTip(deleteButton,
            "Удалить товар, выбранный в таблице (с подтверждением)");
        toolTip.SetToolTip(addButton, "Сохранить новый товар на сервере");
        toolTip.SetToolTip(nameTextBox, "Название товара, от 2 символов");
        toolTip.SetToolTip(categoryTextBox, "Группа товара в каталоге");
        toolTip.SetToolTip(priceNumeric, "Цена за единицу товара, руб.");
        toolTip.SetToolTip(stockNumeric, "Сколько штук товара есть на складе");
        toolTip.SetToolTip(productsGrid,
            "Список товаров. Двойной щелчок — карточка товара с остатком; " +
            "выберите строку, чтобы удалить товар");
        toolTip.SetToolTip(prevButton, "Предыдущая страница списка");
        toolTip.SetToolTip(nextButton, "Следующая страница списка");

        // 2. Серый текст-пример в пустых полях
        nameTextBox.PlaceholderText = "Например: Игрушка для кошек";
        categoryTextBox.PlaceholderText = "Например: Игрушки";

        // 3. Справка по F1 для элемента, на котором стоит курсор
        helpProvider.SetHelpString(nameTextBox,
            "Название товара, как оно указано на упаковке. " +
            "От 2 до 100 символов, должно быть уникальным. " +
            "Например: Игрушка для кошек.");
        helpProvider.SetHelpString(categoryTextBox,
            "Группа товара: Корма, Гигиена, Аксессуары, Игрушки. " +
            "Используйте уже существующие названия групп.");
        helpProvider.SetHelpString(priceNumeric,
            "Цена за единицу товара в рублях: от 1 до 1 000 000.");
        helpProvider.SetHelpString(stockNumeric,
            "Сколько штук товара сейчас на складе: от 0 до 100 000.");
        helpProvider.SetHelpString(productsGrid,
            "Список товаров на сервере. Чтобы обновить его, " +
            "нажмите «Загрузить». Подробнее — меню «Справка».");
    }

    // ===== Меню «Справка» =====

    // Справка → Руководство пользователя: открыть HTML-файл в браузере
    private void userGuideMenuItem_Click(object sender, EventArgs e)
    {
        string path =
            Path.Combine(AppContext.BaseDirectory, "Help", "index.html");
        if (!File.Exists(path))
        {
            ShowWarning("Файл справки не найден:" +
                Environment.NewLine + path);
            return;
        }

        // UseShellExecute = true — открыть файл программой по умолчанию
        Process.Start(new ProcessStartInfo(path) { UseShellExecute = true });
    }

    // Справка → О программе
    private void aboutMenuItem_Click(object sender, EventArgs e)
    {
        MessageBox.Show(
            "Зоомагазин «Карась» — управление товарами" + Environment.NewLine +
            $"Версия {Application.ProductVersion}" + Environment.NewLine +
            "Курсовой проект" + Environment.NewLine +
            "Автор: [ФИО], группа [группа]",
            "О программе", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    // ===== Вспомогательные методы =====

    // Отмечает значком ErrorProvider поля, не прошедшие проверку
    private void ShowFieldErrors(ValidationProblem? problem)
    {
        if (problem?.Errors is null)
            return;

        // Имя свойства в ответе сервера → поле ввода на форме
        var fields = new Dictionary<string, Control>(
            StringComparer.OrdinalIgnoreCase)
        {
            ["Name"] = nameTextBox,
            ["Category"] = categoryTextBox,
            ["Price"] = priceNumeric,
            ["Stock"] = stockNumeric,
        };

        foreach (var (field, messages) in problem.Errors)
        {
            if (fields.TryGetValue(field, out Control? control))
                errorProvider.SetError(control, string.Join(" ", messages));
        }
    }

    // Ответ 400 → общий текст для окна сообщения
    private static string FormatValidationErrors(ValidationProblem? problem)
    {
        if (problem?.Errors is null || problem.Errors.Count == 0)
            return "Данные не прошли проверку на сервере.";

        IEnumerable<string> messages =
            problem.Errors.SelectMany(pair => pair.Value);
        return "Исправьте ошибки (поля отмечены красным значком):" +
            Environment.NewLine + string.Join(Environment.NewLine, messages);
    }

    // Режим «идёт операция»: кнопки недоступны, индикатор виден
    private void SetBusy(bool busy, string status = "")
    {
        loadButton.Enabled = !busy;
        addButton.Enabled = !busy;
        deleteButton.Enabled = !busy;
        prevButton.Enabled = !busy && _page > 1;
        nextButton.Enabled = !busy && _page < _totalPages;
        cancelButton.Enabled = busy && _loadCts is not null;
        progressBar.Visible = busy;
        if (status.Length > 0)
            statusLabel.Text = status;
    }

    // Русские заголовки столбцов таблицы
    private void SetupGridHeaders()
    {
        SetHeader(nameof(ProductListItem.Id), "№");
        SetHeader(nameof(ProductListItem.Name), "Название");
        SetHeader(nameof(ProductListItem.Category), "Категория");
        SetHeader(nameof(ProductListItem.Price), "Цена, руб.");
    }

    private void SetHeader(string propertyName, string headerText)
    {
        if (productsGrid.Columns[propertyName] is DataGridViewColumn column)
            column.HeaderText = headerText;
    }

    // Единое окно предупреждения — принцип согласованности
    private static void ShowWarning(string message) =>
        MessageBox.Show(message, "Зоомагазин «Карась»",
            MessageBoxButtons.OK, MessageBoxIcon.Warning);
}
