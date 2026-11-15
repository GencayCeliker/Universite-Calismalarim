package yodev;

public class soru2 {
    public static void main(String[] args) {
        //klmn hafleriyele biten büyük küçük önemli değil 
        String[][] bilgi = {
            { "1", "Yeter", "Bezar", "35645632145" },
            { "2", "Yunus Emre", "Günay", "12345678901" },
            { "3", "Habibe ", "Kaya", "23456789012" },
            { "4", "Kerem", "Çetin", "34567890123" },
            { "5", "Eda", "Uysal", "45678901234" },
            { "6", "Emrah", "Çapkan", "56789012345" },
            { "7", "İlayda", "Bıyık", "67890123456" },
            { "8", "Eyyüp", "Babat", "78901234567" },
            { "9", "Zehra", "Kıroğlu", "89012345678" },
            { "10", "Gencay", "Çeliker", "90123456789" }//Burda dizi bittiği için , yok

        };
        for(int i=0;i<bilgi.length;i++){
            String  sor= bilgi[i][1].toLowerCase()+ bilgi[i][2].toLowerCase();
            if(sor.endsWith("k")||sor.endsWith("l")|| sor.endsWith("m")|| sor.endsWith("n")){
                System.out.println("No"+  bilgi[i][0] + ", Ad: " + bilgi[i][1] + ", Soyad: " + bilgi[i][2] + ", TC: " +bilgi[i][3]);
            }
        }
    }
}
