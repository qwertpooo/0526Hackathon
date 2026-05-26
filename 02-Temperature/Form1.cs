namespace _02_Temperature
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void NumberButton_Click(object sender, EventArgs e)
        {
            var btn = (Button)sender;//小括號強制轉型，將觸發事件的來源轉型為Button
            // 將按鈕上的文字 (例如 "1" 或 ".") 附加到 TextBox 中
            textBox1.Text += btn.Text;//A += B 等同於 A = A + B,保留 A 原本的值，把它加上 B 之後，再存回 A 裡面
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button9_Click(object sender, EventArgs e)
        {

        }

        //清除
        private void ClearButton_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            lblResult.Text = "";
            radioButton1.Checked = false;
            radioButton2.Checked = false;        
        }

        private void ConvertButton_Click(object sender, EventArgs e)
        {
            // 將輸入框的文字轉換為小數數字
            double inputTemp = double.Parse(textBox1.Text);

            // 準備一個變數來裝計算結果 (因為除法運算結果會有小數，所以這裡還是要用 double)
            double result = 0;
            if (radioButton1.Checked)
            {
                result = (9 / 5) * inputTemp + 32;
                lblResult.Text = $"結果：{inputTemp}°C = {result} °F";
            }
            else if (radioButton2.Checked)
            {
                result = (inputTemp - 32) * (5 / 9);
                lblResult.Text = $"結果：{inputTemp}°F = {result} °C";
            }
            else
            {
                lblResult.Text = "請先選擇轉換方式！";
            }
        }
        private void buttonDot_Click(object sender, EventArgs e)
        {
            if (!textBox1.Text.Contains("."))
            {
                textBox1.Text += ".";
            }
        }
    }
}
