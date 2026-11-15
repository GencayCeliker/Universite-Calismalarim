package TANIMLAMA;
public class QUICK {
	public static void main(String[] args) {
		int[] A = { 7, 90, 5, 74, 36, 65, 42, 81, 1, 96 };
		QS(A, 0, A.length - 1);
		for (int K = 0; K < A.length; K++)
			System.out.println(A[K]);
	}

	public static void QS(int[] DIZI, int BS, int BT) {
		if (BS < BT) {
			int N = PARCALA(DIZI, BS, BT);
			QS(DIZI, BS, N - 1);
			QS(DIZI, N + 1, BT);
		}
	}

	public static int PARCALA(int[] dizi, int bs, int bt) {
		int X = dizi[bt];
		int i = bs-1;
		for (int j = bs; j < bt; j++)
			if (dizi[j] <= X) {
				i++;
				int tmp = dizi[i];
				dizi[i] = dizi[j];
				dizi[j] = tmp;
			}
		int tmp2 = dizi[i + 1];
		dizi[i + 1] = dizi[bt];
		dizi[bt] = tmp2;
		return i + 1;
	}
}
