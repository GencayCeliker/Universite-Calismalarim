package odevler;

public class bayram2 {

	public static void main(String[] args) {
		String[][] bilgi= {
				{"1" , "Emirhan" , "Torun" , "654565837140"},
				{"2" , "Bayram" , "Sütçü" , "68578237140"},
				{"3" , "Adahan" , "Karadeniz" , "63965837140"},
				{"4" , "Rümeysa" , "Güven" , "38465837140"},
				{"5" , "Yusuf" , "Erdoğansal" , "35465837140"},
				{"6" , "Hüseyin" , "yüce" , "94415837140"},
				{"7" , "İmdatsal" , "köksal" , "90065837140"},
				{"8" , "Miraçsal" , "Alaca" , "15265837140"},
				{"9" , "Davut" , "Güney" , "18865837140"},
				{"10", "Muratsal" , "Sezen" , "40465837140"}
		};
		//SORU:adında veya soyadında a harfi taşıyan kişilern buyuk küçük onemli olmaksızın sıra no ve TC ve adsoyad yazınız.
		for(int i=0; i<bilgi.length;i++) {
			if (bilgi[i][1].toUpperCase().contains("A")|| bilgi[i][2].toUpperCase().contains("A")) {
				
				System.out.println("NO: "+bilgi[i][0]);
				System.out.println("Ad: "+bilgi[i][1]);	
				System.out.println("Soyad: "+bilgi[i][2]);	
				System.out.println("TC: "+bilgi[i][3]);
				System.out.println("-------------------");	
				
			}
		}
		//SORU:soy adı k l m n ile biten kişilerin bilgilerini yaz
		
		for(int i=0; i<bilgi.length;i++) {
			if(bilgi[i][2].endsWith("k")|| bilgi[i][2].endsWith("l")||bilgi[i][2].endsWith("m")||bilgi[i][2].endsWith("n")) {
				
				System.out.println("NO: "+bilgi[i][0]);
				System.out.println("Ad: "+bilgi[i][1]);	
				System.out.println("Soyad: "+bilgi[i][2]);	
				System.out.println("TC: "+bilgi[i][3]);
				System.out.println("-------------------");	
				
			}
		}
		
		//SORU:adında yada soyadında herhangibir yerinde an yada sal bulunan kişilerin bilgilerini yaz
		
		for(int i=0; i<bilgi.length;i++) {
		if(bilgi[i][1].contains("an") || bilgi[i][1].contains("sal") || bilgi[i][2].contains("sal") || bilgi[i][2].contains("an")) {
			
			System.out.println("NO: "+bilgi[i][0]);
			System.out.println("Ad: "+bilgi[i][1]);	
			System.out.println("Soyad: "+bilgi[i][2]);	
			System.out.println("TC: "+bilgi[i][3]);
			System.out.println("-------------------");	
			
			
		}
		}
		
	}

}
