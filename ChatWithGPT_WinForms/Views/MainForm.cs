using ChatWithGPT_WinForms.Model;
using ChatWithGPT_WinForms.Presenters;
using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace ChatWithGPT_WinForms.Views
{
    public partial class MainForm : Form
    {
        private ChatPresenter _presenter;   // không readonly để tạo sau khi nhập baseUrl
        private int _currentSessionId = 0;

        private string _baseUrl = "";
        private string _modelName = "";
        private string _systemPrompt = "";

        public MainForm()
        {
            InitializeComponent();

            // 1) Nhập địa chỉ server (có thể dán http://127.0.0.1:1234 hoặc http://localhost:1234)
            _baseUrl = Interaction.InputBox(
                "Nhập địa chỉ server LM Studio (vd: http://127.0.0.1:1234 hoặc http://localhost:1234)\n" +
                "Lưu ý: chương trình sẽ tự thêm /v1/ nếu thiếu.",
                "Địa chỉ server",
                "http://127.0.0.1:1234"
            ).Trim();

            // 2) Nhập tên model
            _modelName = Interaction.InputBox(
                "Nhập tên model (đúng với LM Studio). Ví dụ: mistral-7b-instruct / nous-hermes-2-mistral-7b-dpo",
                "Chọn Model",
                "mistral-7b-instruct"
            ).Trim();

            // 3) Nhập system prompt
            _systemPrompt = Interaction.InputBox(
                "Nhập system prompt (vai trò trợ lý):",
                "System Prompt",
                "Bạn là trợ lý, hãy trả lời ngắn gọn và rõ ràng."
            ).Trim();

            // Khởi tạo Presenter với baseUrl người dùng nhập
            _presenter = new ChatPresenter(_baseUrl);

            LoadSessionList();

            if (lstSessions.Items.Count == 0)
            {
                var s = _presenter.NewSession("Phiên mới");
                _currentSessionId = s.Id;
                LoadSessionList(selectId: s.Id);
                LoadMessages(s.Id);
            }
        }

        private void LoadSessionList(int? selectId = null)
        {
            lstSessions.DataSource = _presenter.LoadSessions();
            if (selectId.HasValue)
            {
                for (int i = 0; i < lstSessions.Items.Count; i++)
                {
                    var s = (ChatSession)lstSessions.Items[i]!;
                    if (s.Id == selectId.Value) { lstSessions.SelectedIndex = i; break; }
                }
            }
        }

        private void LoadMessages(int sessionId)
        {
            rtbChat.Clear();
            var msgs = _presenter.LoadMessages(sessionId);
            foreach (var m in msgs)
            {
                var prefix = m.Role == "user" ? "🧑 Bạn" :
                             m.Role == "assistant" ? "🤖 BOT" : "ℹ️";
                rtbChat.AppendText($"{prefix}: {m.Content}\n");
            }
            rtbChat.AppendText("\n");
        }

        private async void btnSend_Click(object sender, EventArgs e)
        {
            var text = txtUserInput.Text.Trim();
            if (string.IsNullOrWhiteSpace(text) || _currentSessionId == 0) return;

            rtbChat.AppendText($"🧑 Bạn: {text}\n");
            txtUserInput.Clear();
            btnSend.Enabled = false;

            // gửi kèm history để bot nhớ cuộc trò chuyện cũ
            var reply = await _presenter.SendWithHistoryAsync(
                sessionId: _currentSessionId,
                modelName: _modelName,
                systemPrompt: _systemPrompt,
                userInput: text,
                historyLimit: 20
            );

            rtbChat.AppendText($"🤖 BOT: {reply}\n\n");
            btnSend.Enabled = true;

            LoadSessionList(selectId: _currentSessionId);
        }

        private void lstSessions_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstSessions.SelectedItem is ChatSession s)
            {
                _currentSessionId = s.Id;
                _presenter.SelectSession(_currentSessionId);
                LoadMessages(_currentSessionId);
            }
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            var s = _presenter.NewSession("Phiên mới");
            _currentSessionId = s.Id;
            LoadSessionList(selectId: s.Id);
            LoadMessages(s.Id);
        }

        private void btnRename_Click(object sender, EventArgs e)
        {
            if (lstSessions.SelectedItem is not ChatSession s) return;
            var newTitle = Interaction.InputBox("Nhập tiêu đề mới:", "Đổi tên phiên", s.Title);
            if (!string.IsNullOrWhiteSpace(newTitle))
            {
                _presenter.RenameSession(s.Id, newTitle.Trim());
                LoadSessionList(selectId: s.Id);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (lstSessions.SelectedItem is not ChatSession s) return;
            if (MessageBox.Show("Xoá phiên này? (không thể khôi phục)", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                _presenter.DeleteSession(s.Id);
                _currentSessionId = 0;
                LoadSessionList();
                rtbChat.Clear();
            }
        }

        private void txtUserInput_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && !e.Shift)
            {
                e.SuppressKeyPress = true;
                btnSend_Click(sender, e);
            }
        }
    }
}
