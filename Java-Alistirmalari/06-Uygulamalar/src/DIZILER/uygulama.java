package DIZILER;

public class uygulama {

	public static void main(String[] args) {
		int[] dizi = { 3, 15, 9, 45, 90, 1 };
		int enb = dizi[0];
		for (int i = 1; i <= dizi.length - 1; i++)
			if (enb < dizi[i])
				enb = dizi[i];

		System.out.print("En Bİg Dick dizi elemanı: " + enb);

	}

}
