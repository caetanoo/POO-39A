using System.Windows;


namespace Jogodecombinacao
{

    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        // atributos 
        // metodos 
        //propiedades
        /// </summary>
        /// 
      
       

        void meumetodo(int a, int b)
        {
            // corpo do metodo 
            Estudante caetano=new Estudante();
            Retangulo 4lados=new Retangulo();
            Livro UltraAprendizado=new Livro();

        }

        string meumetodoString()
        {
            return "uma string qualquer ";
        }

        public MainWindow()
        {
            InitializeComponent();

            meumetodo(1,5);

            string minhastring = meumetodoString();

            textblockprimeiro.Text = "outra coisa qualquer";
        }
    }
}