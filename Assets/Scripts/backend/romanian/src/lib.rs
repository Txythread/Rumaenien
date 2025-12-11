pub fn add(left: u64, right: u64) -> u64 {
    left + right
}


#[unsafe(no_mangle)]
pub extern "C" fn get_num() -> i32 {
	return 0x67;
}

#[cfg(test)]
mod tests {
    use super::*;

    #[test]
    fn it_works() {
        let result = add(2, 2);
        assert_eq!(result, 4);
    }
}
