
public class tekboyutkarakter3 {
    public static void main(String[] args) {
        // equals parametre: String değişken ile parametrede kullandığımız
        // stringifadenin eşit olup olmadığnı kontrol eder

        // equalsIgnorCase(Parametre):equals parametre: String değişken ile parametrede
        // kullandığımız
        // string ifadenin Harflerine Büyük küçük olupolmadığına bakmadan eşit olup
        // olmadığını kontrol eder

        // startsWithe(Parametre): string değişkenin parametre ile başlayıp başlamdığına
        // bakar

        // endsWith(parametresi): String değişkenin parametrede verilern string ifade
        // ile bitip bitmediğini kontrol eder

        // contains(Parametresi): String değişkenin parametrede verilen ifadeyi içerip
        // içermediğine kontol eder.
        // sırano ad s.a tc no
        String[][] bilgi = {
            { "1", "Yeter", "Bezar", "35645632145" },
            { "2", "Ali", "Veli", "12345678901" },
            { "3", "Ayşe", "Fatma", "23456789012" },
            { "4", "Mehmet", "Can", "34567890123" },
            { "5", "Ahmet", "Yılmaz", "45678901234" },
            { "6", "Zeynep", "Kara", "56789012345" },
            { "7", "Murat", "Demir", "67890123456" },
            { "8", "Elif", "Çelik", "78901234567" },
            { "9", "Hasan", "Koç", "89012345678" },
            { "10", "Hüseyin", "Yıldız", "90123456789" }//Burda dizi bittiği için , yok

        };
        //flash
        //Soru1: adında yada soy adında a harfi taşıyan kişilerin büyük küçük önemli değil sıra a numarısı
        //Soru2: "klmn" hafleriyele biten büyük küçük önemli değil 
        //Soru3: adında yada soy adının herhangi bir yerinde er yada sal bulunan kişilerin bilgilerini yaz
    

        //tc si 3 le başlayan öğrencinin ad soy ad tc sıra no  listeleyin ekrana yazdırın
        for(int i=0;i<bilgi.length;i++){
            if(bilgi[i][3].equalsIgnoreCase("a")){
                System.out.println("No"+  bilgi[i][0] + ", Ad: " + bilgi[i][1] + ", Soyad: " + bilgi[i][2] + ", TC: " +bilgi[i][3]);
            }
        }
        
       /*  for (String[] kisi : bilgi) {
            if (kisi[3].startsWith("3")) {
            System.out.println("No: " + kisi[0] + ", Ad: " + kisi[1] + ", Soyad: " + kisi[2] + ", TC: " + kisi[3]);
            }
        }*/
    
     
        
    }
}
