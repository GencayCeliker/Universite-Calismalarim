package yodev;

public class soru1 {
    public static void main(String[] args) {
        String[][] bilgi = {
                { "1", "Yater", "Bezar", "35645632145" },
                { "2", "Yunus Emre", "Günay", "12345678901" },
                { "3", "Habibe ", "Kaya", "23456789012" },
                { "4", "Kerem", "Çetin", "34567890123" },
                { "5", "Eda", "UysAl", "45678901234" },
                { "6", "Emrah", "Çapkan", "56789012345" },
                { "7", "İlayda", "Bıyık", "67890123456" },
                { "8", "Eyyüp", "Babat", "78901234567" },
                { "9", "Zehra", "Kıroğlu", "89012345678" },
                { "10", "Gencay", "Çeliker", "90123456789" }
        };

        for (int i = 0; i < bilgi.length; i++) {
            if (bilgi[i][1].toLowerCase().contains("a") || bilgi[i][2].toLowerCase().contains("a")) {
                System.out.println("No: " + bilgi[i][0] + ", Ad: " + bilgi[i][1] + ", Soyad: " + bilgi[i][2] + ", TC: "
                        + bilgi[i][3]);
            }
        }
    }
}
