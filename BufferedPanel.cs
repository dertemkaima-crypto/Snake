using System.Windows.Forms;

namespace Snake
{
    /// <summary>
    /// Панель с двойной буферизацией - используется как игровое поле.
    ///
    /// Зачем: обычная Panel при частой перерисовке мерцает. Windows сначала
    /// заливает фон, потом рисует содержимое, и глаз успевает это заметить.
    /// При двойной буферизации всё сначала рисуется в невидимую картинку
    /// в памяти, а потом выводится на экран одним куском.
    /// </summary>
    public partial class BufferedPanel : Panel
    {
        public BufferedPanel()
        {
            this.DoubleBuffered = true;   // главное свойство - включаем буфер

            // Дополнительные стили отрисовки:
            // AllPaintingInWmPaint  - весь рисунок только в ответ на сообщение Windows (без мерцания фона)
            // UserPaint             - элемент рисуем мы сами через событие Paint
            // OptimizedDoubleBuffer - включаем оптимизированный двойной буфер
            // ResizeRedraw          - перерисовывать при изменении размера
            this.SetStyle(ControlStyles.AllPaintingInWmPaint |
                          ControlStyles.UserPaint |
                          ControlStyles.OptimizedDoubleBuffer |
                          ControlStyles.ResizeRedraw, true);
            this.UpdateStyles();
        }
    }
}
