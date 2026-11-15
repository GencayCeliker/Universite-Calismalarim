package SITRINGISLEMLER;

public class Islem33 {
		public static void main(String[] args) {
		     //String değerleri karşılaştırma
			//equals(Parametre): değişkenin parametrede verilen ifadeyi eşit olup olmadığnı karşılaştırın
		   //equalsIgnoreCase(Parametre): parametrede verilen ifadeye eşit olup olmadığnı duyarsız şekilde karşılaştırın.
		  //startsiWith(Parametre):değişkeni parametrede belirtilen iffade ile başlayıp başlamığnı karşılaştırır.
		 //endsWith(parametre):	değişkeni parametrede belirtilen iffade ile bitip bitmediğni karşılaştırır.	
		//contains(parametre):değişkeni parametrede belirtilen ifadeyi içerip içermediğni karşılaştırır.

			//String[][] bilgi=new String[10][4];
			String[][] bilgi= {
					{"1" , "Emirhan" , "Torun" , "654565837140"},
					{"2" , "Bayram" , "Sütçü" , "68578237140"},
					{"3" , "Adahan" , "Karadeniz" , "63965837140"},
					{"4" , "Rümeysa" , "Güven" , "38465837140"},
					{"5" , "Yusuf" , "Erdoğan" , "35465837140"},
					{"6" , "Hüseyin" , "yüce" , "94415837140"},
					{"7" , "voleybol" , "top" , "90065837140"},
					{"8" , "Miraç" , "Alaca" , "15265837140"},
					{"9" , "Davut" , "Güney" , "18865837140"},
					{"10", "Murat" , "Sezen" , "40465837140"}
			};
			//Soru 1:İsminin ilk Harfi M ile başlayan Kişilerin Ad,Soyad larını ekrana yazdıran Java kodu
		    System.out.println("İsminin İlk Harfi 'M' ile Başlayan Kişiler:");

		    for (int i = 0; i < bilgi.length; i++) {
		        if (bilgi[i][1].startsWith("M")) { 
		            System.out.println("Ad: " + bilgi[i][1] + ", Soyad: " + bilgi[i][2]);
		        }
		    }
		    System.out.println(" ");
		    System.out.println(" ");
		  //SORU 2: TC kimlik numarası 6 ile başlayan kişilerin tüm bilgilerini ekrana yazdıran JAVA kodunu tasarlayınız.
		    System.out.println("TC Kimlik Numarası 6 ile Başlayan Kişiler:");
		    for (String[] kisi : bilgi) {
		        if (kisi[3].startsWith("6")) {
		            System.out.println("NO: " + kisi[0] + ", Ad: " + kisi[1] + ", Soyad: " + kisi[2] + ", TC: " + kisi[3]);
		        }
		    }
		    System.out.println(" ");
		    System.out.println(" ");
		  //Soru 3:Soy adında Duyarsız E harfi bulunan kişilerin ad ve soy adlarını Ekrana yazdıran Java kodunu tasarlayınız.
		    for(int i=0; i<bilgi.length;i++) {
		    	if(bilgi[i][2].contains("e")) {
		    		System.out.println("Ad: "+bilgi[i][1]);	
					System.out.println("Soyad: "+bilgi[i][2]);
		    	}
		    }
		    
		    
	}
}
