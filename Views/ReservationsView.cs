using SahneO.Controllers;
using SahneO.Models;

namespace SahneO.Views;

public class ReservationsView : Form
{
    public ReservationsView(User user,TheatreController controller)
    {
        Ui.Style(this);Text="SahneO | Rezervasyonlarım";ClientSize=new Size(900,600);Controls.Add(Ui.Header("Rezervasyonlarım","Biletlerini görüntüle ve yaklaşan seanslarını takip et."));
        var grid=new DataGridView{Dock=DockStyle.Fill,ReadOnly=true,AutoGenerateColumns=false,AllowUserToAddRows=false,BackgroundColor=Color.White,BorderStyle=BorderStyle.None,SelectionMode=DataGridViewSelectionMode.FullRowSelect,AutoSizeColumnsMode=DataGridViewAutoSizeColumnsMode.Fill};
        grid.Columns.Add(new DataGridViewTextBoxColumn{HeaderText="No",DataPropertyName="Id"});grid.Columns.Add(new DataGridViewTextBoxColumn{HeaderText="Oyun",DataPropertyName="PlayTitle"});grid.Columns.Add(new DataGridViewTextBoxColumn{HeaderText="Salon",DataPropertyName="HallName"});grid.Columns.Add(new DataGridViewTextBoxColumn{HeaderText="Tarih",DataPropertyName="StartsAt",DefaultCellStyle=new DataGridViewCellStyle{Format="dd.MM.yyyy HH:mm"}});grid.Columns.Add(new DataGridViewTextBoxColumn{HeaderText="Koltuk",DataPropertyName="SeatCode"});grid.Columns.Add(new DataGridViewTextBoxColumn{HeaderText="Tutar",DataPropertyName="Price"});grid.Columns.Add(new DataGridViewTextBoxColumn{HeaderText="Durum",DataPropertyName="Status"});
        var data=controller.GetReservations(user.Id);grid.DataSource=data;Controls.Add(grid);grid.BringToFront();var cancel=Ui.Button("Seçili Rezervasyonu İptal Et");cancel.Dock=DockStyle.Bottom;Controls.Add(cancel);cancel.Click+=(s,e)=>{if(grid.CurrentRow?.DataBoundItem is not Reservation r){MessageBox.Show("Bir rezervasyon seçin.");return;}if(r.Status!="Aktif"){MessageBox.Show("Bu rezervasyon zaten iptal edilmiş.");return;}if(MessageBox.Show("Rezervasyonu iptal etmek istiyor musunuz?","Onay",MessageBoxButtons.YesNo)!=DialogResult.Yes)return;try{controller.CancelReservation(r.Id,user.Id);grid.DataSource=controller.GetReservations(user.Id);MessageBox.Show("Rezervasyon iptal edildi.");}catch(Exception ex){MessageBox.Show(ex.Message);}};
    }
}
