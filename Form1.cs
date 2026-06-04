namespace TicTacToe;

public partial class Form1 : Form
{
    Button[,] grid = new Button[3, 3];
    char[,] board = new char[3, 3];
    char turn = 'X';
    bool done;

    Label lblTurn = null!;
    Button btnNew = null!;

    static readonly Color clrX = Color.FromArgb(33, 150, 243);
    static readonly Color clrO = Color.FromArgb(244, 67, 54);
    static readonly Color clrWin = Color.FromArgb(200, 230, 201);

    public Form1()
    {
        InitializeComponent();
        BuildBoard();
    }

    void BuildBoard()
    {
        lblTurn = new Label
        {
            Text = "X's turn",
            Font = new Font("Segoe UI", 14F, FontStyle.Bold),
            ForeColor = clrX,
            AutoSize = true,
            Location = new Point(24, 18)
        };
        Controls.Add(lblTurn);

        int sz = 88, gap = 6, left = 24, top = 58;

        for (int r = 0; r < 3; r++)
        {
            for (int c = 0; c < 3; c++)
            {
                var btn = new Button
                {
                    Size = new Size(sz, sz),
                    Location = new Point(left + c * (sz + gap), top + r * (sz + gap)),
                    Font = new Font("Segoe UI", 28F, FontStyle.Bold),
                    FlatStyle = FlatStyle.Flat,
                    BackColor = Color.White,
                    Cursor = Cursors.Hand,
                    Tag = (r, c)
                };
                btn.FlatAppearance.BorderColor = Color.FromArgb(180, 180, 180);
                btn.FlatAppearance.BorderSize = 1;
                btn.Click += OnCellClick;

                grid[r, c] = btn;
                Controls.Add(btn);
            }
        }

        btnNew = new Button
        {
            Text = "New Game",
            Size = new Size(120, 36),
            Location = new Point(24, top + 3 * (sz + gap) + 16),
            Font = new Font("Segoe UI", 10F),
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.FromArgb(96, 125, 139),
            ForeColor = Color.White,
            Cursor = Cursors.Hand
        };
        btnNew.FlatAppearance.BorderSize = 0;
        btnNew.Click += (_, _) => Reset();
        Controls.Add(btnNew);
    }

    void OnCellClick(object? sender, EventArgs e)
    {
        if (done) return;

        var btn = (Button)sender!;
        var (r, c) = ((int, int))btn.Tag!;

        if (board[r, c] != '\0') return;

        board[r, c] = turn;
        btn.Text = turn.ToString();
        btn.ForeColor = turn == 'X' ? clrX : clrO;
        btn.Enabled = false;

        if (CheckWin(out int wr, out int wc, out string kind))
        {
            done = true;
            HighlightWin(wr, wc, kind);
            lblTurn.Text = $"{turn} wins!";
            lblTurn.ForeColor = turn == 'X' ? clrX : clrO;
            return;
        }

        if (IsDraw())
        {
            done = true;
            lblTurn.Text = "Draw";
            lblTurn.ForeColor = Color.Gray;
            return;
        }

        turn = turn == 'X' ? 'O' : 'X';
        lblTurn.Text = $"{turn}'s turn";
        lblTurn.ForeColor = turn == 'X' ? clrX : clrO;
    }

    bool CheckWin(out int r, out int c, out string kind)
    {
        r = c = 0;
        kind = "";

        for (int i = 0; i < 3; i++)
        {
            if (board[i, 0] != '\0' && board[i, 0] == board[i, 1] && board[i, 1] == board[i, 2])
            {
                r = i; kind = "row";
                return true;
            }
            if (board[0, i] != '\0' && board[0, i] == board[1, i] && board[1, i] == board[2, i])
            {
                c = i; kind = "col";
                return true;
            }
        }

        if (board[0, 0] != '\0' && board[0, 0] == board[1, 1] && board[1, 1] == board[2, 2])
        {
            kind = "diag1";
            return true;
        }
        if (board[0, 2] != '\0' && board[0, 2] == board[1, 1] && board[1, 1] == board[2, 0])
        {
            kind = "diag2";
            return true;
        }

        return false;
    }

    void HighlightWin(int wr, int wc, string kind)
    {
        if (kind == "row")
        {
            for (int i = 0; i < 3; i++) grid[wr, i].BackColor = clrWin;
        }
        else if (kind == "col")
        {
            for (int i = 0; i < 3; i++) grid[i, wc].BackColor = clrWin;
        }
        else if (kind == "diag1")
        {
            grid[0, 0].BackColor = grid[1, 1].BackColor = grid[2, 2].BackColor = clrWin;
        }
        else
        {
            grid[0, 2].BackColor = grid[1, 1].BackColor = grid[2, 0].BackColor = clrWin;
        }
    }

    bool IsDraw()
    {
        for (int r = 0; r < 3; r++)
            for (int c = 0; c < 3; c++)
                if (board[r, c] == '\0') return false;
        return true;
    }

    void Reset()
    {
        turn = 'X';
        done = false;

        for (int r = 0; r < 3; r++)
        {
            for (int c = 0; c < 3; c++)
            {
                board[r, c] = '\0';
                var btn = grid[r, c];
                btn.Text = "";
                btn.Enabled = true;
                btn.BackColor = Color.White;
            }
        }

        lblTurn.Text = "X's turn";
        lblTurn.ForeColor = clrX;
    }
}
