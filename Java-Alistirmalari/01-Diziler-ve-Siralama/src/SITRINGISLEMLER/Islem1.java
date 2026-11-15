package SITRINGISLEMLER;
import java.util.Scanner;
public class Islem1 {

	/*public static void main(String[] args) {
		try (//JAVA da String metotları;
				//------------------------
				//char	   : sadece tek karakter barındıran değişken tipi.
				//String   : bir ya da dahafazla karakter barındıran değişken tipi.
				//length() : String değişkenin içinde barındırdığı karakter sayısını geri döndürür.
				//indexOf("Parametre"): Parametrede belirtilen karakterin string içerisinde ilk defa karşılaşıldığı index numarasını veriri.
				//substring("Parametre"):değişkenin başlangıç indexinden bitiş indexine kadar olan kısmını geri döndürür.
		Scanner read = new Scanner(System.in)) {
			String aylar="OcakŞubatMartNisanMayısHaziranTemmuzAğustosEylülEkimKasimAralık";
			System.out.println(aylar.length()); // aylar string'inin uzunluğunu bulmak istiyoruz.
			System.out.println(aylar.indexOf("Mayıs")); // Mayıs'ın başlagıç indexini bulmak istiyoruz.
			System.out.println(aylar.substring(23,30)); // Haziranı bulmak istiyoruz (çıkartmak).
			System.out.println(aylar.toUpperCase());
			System.out.println(aylar.toUpperCase());
			System.out.println("Şehir ismi giriniz: ");
			String sehir=read.next();
			System.out.println("Girdiğiniz Şehirin Harf Sayısı: "+sehir.length());
			System.out.println("Girdiğiniz Şehirdeki ilk A Harfi İndexi: "+(sehir.toUpperCase().indexOf("A")+1)+". sıradadır");
			System.out.println("Girdiğiniz Şehirin 3-5. karakterleri: "+sehir.substring(2,5));
			System.out.println("Girdiğiniz Şehirin Büyük Harfle yazılışı: "+sehir.toUpperCase());
			System.out.println("Girdiğiniz Şehirin Küçük Harfle yazılışı: "+sehir.toLowerCase());
		}*/

		//public class bayramödevi {
			
			
		    private static final String[] birler = {"", "Bir", "İki", "Üç", "Dört", "Beş", "Altı", "Yedi", "Sekiz", "Dokuz"};
		    private static final String[] onlar = {"", "On", "Yirmi", "Otuz", "Kırk", "Elli", "Altmış", "Yetmiş", "Seksen", "Doksan"};
		    private static final String[] binler = {"", "Bin", "Milyon"};
			
			

			public static void main(String[] args) {



				        Scanner scanner = new Scanner(System.in);
				        System.out.print("Bir sayı girin (6 basamaklı pozitif sayı): ");
				        int sayi = scanner.nextInt();

				        
				        if (sayi > 0 && sayi < 999999) {
				            int yüzbinler=(sayi/100000)%10;
				            int onbinler=(sayi/10000)%10;
				            int binler=(sayi/1000)%10;
				            int yüzler=(sayi/100)%10;
				            int onlar=(sayi/10)%10;
				            int birler=(sayi/1)%10;
				            System.out.println("basamaklar: "
				            +"\n" +"birler basamağı: "+birler
				            +"\n" +"onlar basamağı: "+onlar
				            +"\n" +"yüzler basamağı: "+yüzler
				            +"\n"+"binler basamağı: "+binler
				      		+"\n"+"onbinler basamağı: "+onbinler
				      		+"\n" +"yüzbinler basamağı: "+yüzbinler);
				            System.out.println("Sayının yazıya dökülmüş hali: " + YaziyaCevir(sayi));
				    
				            
				        } 
				        else {
				        	System.out.println("Lütfen geçerli bir 6 basamaklı pozitif sayı girin.");
				       
				            
				        }   
				    }

				    public static String YaziyaCevir(int sayi) {
				        if (sayi == 0) {
				            return "sıfır";
				        }

				        String yazı = "";
				        int binlikBasamak = sayi / 1000;  
				        int yuzlukBasamak = sayi % 1000;  

				       
				        if (binlikBasamak > 0) {
				            yazı += birler[binlikBasamak] + " " + binler[1] + " ";
				        }

				       
				        if (yuzlukBasamak > 0) {
				            int yuz = yuzlukBasamak / 100;
				            int on = (yuzlukBasamak % 100) / 10;
				            int bir = yuzlukBasamak % 10;

				            if (yuz > 0) {
				                yazı += birler[yuz] + " Yüz ";
				            }

				            if (on > 0) {
				                yazı += onlar[on] + " ";
				            }

				            if (bir > 0) {
				                yazı += birler[bir] + " ";
				            }
				        }

				        return yazı.trim();  
				    }
				}
