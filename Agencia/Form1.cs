using System.Data;

namespace Agencia
{
    public partial class Form1 : Form
    {
        DataSet createData = new DataSet();
        public Form1()
        {
            InitializeComponent();
            createData.ReadXml("D:\\Documents\\Base_DAS\\Reservas.xml");
            Master_Detail();
            Actualizar();
        }
        public void Master_Detail()
        {
            DataRelation relation_Client_Reserva = new DataRelation
                (
                    "FK_CLIENT_RESERVA",
                    createData.Tables["Cliente"].Columns["DNI"],
                    createData.Tables["Reserva"].Columns["DNI"]
                );
            createData.Relations.Add(relation_Client_Reserva);
            DataRelation relation_Viaje_Reserva = new DataRelation
                (
                    "FK_VIAJE_RESERVA",
                    createData.Tables["Viaje"].Columns["ID"],
                    createData.Tables["Reserva"].Columns["ID"]
                );
            createData.Relations.Add (relation_Viaje_Reserva);

        }
        public void Actualizar()
        {

            try
            {
                BindingSource bdAlumnos = new BindingSource();
                BindingSource bdReveras = new BindingSource();
                BindingSource bdViajes = new BindingSource();

                bdAlumnos.DataSource = createData;
                bdAlumnos.DataMember = "Cliente";

                bdViajes.DataSource = createData;
                bdViajes.DataMember = "Viaje";

                bdAlumnos.CurrentChanged += (ob, sender) =>
                {
                    if ( bdAlumnos.Current is DataRowView fila )
                    {
                        int legajo = Convert.ToInt32(fila["DNI"]);

                        DataView dv = new DataView(createData.Tables["Reserva"]);

                        dv.RowFilter = $"DNI= {legajo} AND ESTADO = 'Pendiente'";
                        
                        
                        Grilla_Reservas.DataSource = dv;

                    }
                };

                Grilla_Clientes.DataSource = bdAlumnos;
                Grilla_Viajes.DataSource = bdViajes;    


            }
            catch( Exception ex )
            {
                MessageBox.Show(ex.Message);
            }

        }

    }
}
